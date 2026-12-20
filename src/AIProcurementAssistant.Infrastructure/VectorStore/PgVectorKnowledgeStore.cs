using AIProcurementAssistant.Application.Abstractions.AI;
using Npgsql;
using Pgvector;

namespace AIProcurementAssistant.Infrastructure.VectorStore;

/// <summary>
/// Stores documents, chunks and the audit log in PostgreSQL and searches the chunks with pgvector.
/// Belgeleri, parçaları ve audit log'u PostgreSQL'de saklar, parçaları pgvector ile arar.
/// </summary>
public class PgVectorKnowledgeStore : IKnowledgeStore
{
    // knowledge_documents: the original files. deleted_at/deleted_by = soft delete.
    // knowledge_chunks: built from the active files. 1024 = size of the qwen3-embedding vectors.
    // knowledge_document_events: the audit log; rows are only added, never changed or deleted.
    // knowledge_documents: orijinal dosyalar. deleted_at/deleted_by = soft delete.
    // knowledge_chunks: aktif dosyalardan üretilir. 1024 = qwen3-embedding vektörlerinin boyutu.
    // knowledge_document_events: audit log; satırlar sadece eklenir, asla değiştirilmez veya silinmez.
    private const string SchemaSql =
        """
        CREATE EXTENSION IF NOT EXISTS vector;

        CREATE TABLE IF NOT EXISTS knowledge_documents (
            name        text PRIMARY KEY,
            content     bytea NOT NULL,
            uploaded_by text NOT NULL,
            uploaded_at timestamptz NOT NULL
        );
        ALTER TABLE knowledge_documents ADD COLUMN IF NOT EXISTS deleted_at timestamptz NULL;
        ALTER TABLE knowledge_documents ADD COLUMN IF NOT EXISTS deleted_by text NULL;

        -- The first version of this table had no page column and no link to documents: start fresh.
        -- Bu tablonun ilk versiyonunda page sütunu ve belgelere bağlantı yoktu: sıfırdan başla.
        DO $$
        BEGIN
            IF EXISTS (SELECT 1 FROM information_schema.tables WHERE table_name = 'knowledge_chunks')
               AND NOT EXISTS (SELECT 1 FROM information_schema.columns
                               WHERE table_name = 'knowledge_chunks' AND column_name = 'page') THEN
                DROP TABLE knowledge_chunks;
            END IF;
        END $$;

        CREATE TABLE IF NOT EXISTS knowledge_chunks (
            id        serial PRIMARY KEY,
            source    text NOT NULL REFERENCES knowledge_documents (name) ON DELETE CASCADE,
            page      integer NULL,
            content   text NOT NULL,
            embedding vector(1024) NOT NULL
        );

        CREATE TABLE IF NOT EXISTS knowledge_document_events (
            id            serial PRIMARY KEY,
            document_name text NOT NULL,
            action        text NOT NULL,
            user_id       text NOT NULL,
            created_at    timestamptz NOT NULL DEFAULT now(),
            details       text NULL
        );
        """;

    private readonly NpgsqlDataSource _dataSource;

    // The store is a singleton: create the tables only once per app start.
    // Store singleton: tabloları uygulama başına sadece bir kere oluştur.
    private readonly SemaphoreSlim _schemaLock = new(1, 1);
    private bool _schemaReady;

    public PgVectorKnowledgeStore(NpgsqlDataSource dataSource)
    {
        _dataSource = dataSource;
    }

    public async Task<bool> SaveDocumentAsync(KnowledgeDocument document, IReadOnlyList<KnowledgeChunk> chunks, string? details,
        CancellationToken cancellationToken = default)
    {
        await using var connection = await OpenConnectionAsync(cancellationToken);

        // Document + chunks + audit log in one transaction: all or nothing.
        // Belge + parçalar + audit log tek transaction'da: ya hepsi ya hiçbiri.
        await using var transaction = await connection.BeginTransactionAsync(cancellationToken);

        // Does a document with this name already exist? Then this upload is an update.
        // FOR UPDATE locks the row, so two uploads of the same file cannot run at the same time.
        // Bu adda belge var mı? Varsa bu yükleme bir güncellemedir.
        // FOR UPDATE satırı kilitler; aynı dosyanın iki yüklemesi aynı anda çalışamaz.
        bool exists;
        await using (var check = new NpgsqlCommand(
            "SELECT 1 FROM knowledge_documents WHERE name = $1 FOR UPDATE;", connection, transaction))
        {
            check.Parameters.AddWithValue(document.Name);
            exists = await check.ExecuteScalarAsync(cancellationToken) is not null;
        }

        // New version: replace the file and clear a soft delete. / Yeni versiyon: dosyayı değiştir, soft delete'i kaldır.
        await using (var upsert = new NpgsqlCommand(
            """
            INSERT INTO knowledge_documents (name, content, uploaded_by, uploaded_at)
            VALUES ($1, $2, $3, $4)
            ON CONFLICT (name) DO UPDATE
            SET content = EXCLUDED.content, uploaded_by = EXCLUDED.uploaded_by, uploaded_at = EXCLUDED.uploaded_at,
                deleted_at = NULL, deleted_by = NULL;
            """, connection, transaction))
        {
            upsert.Parameters.AddWithValue(document.Name);
            upsert.Parameters.AddWithValue(document.Content);
            upsert.Parameters.AddWithValue(document.UploadedBy);
            upsert.Parameters.AddWithValue(document.UploadedAtUtc);
            await upsert.ExecuteNonQueryAsync(cancellationToken);
        }

        await DeleteChunksAsync(connection, transaction, document.Name, cancellationToken);
        await InsertChunksAsync(connection, transaction, chunks, cancellationToken);

        var action = exists ? KnowledgeDocumentActions.Updated : KnowledgeDocumentActions.Uploaded;
        await AddEventAsync(connection, transaction, document.Name, action, document.UploadedBy, details, cancellationToken);

        await transaction.CommitAsync(cancellationToken);
        return exists;
    }

    public async Task<bool> DeleteDocumentAsync(string name, string deletedBy, CancellationToken cancellationToken = default)
    {
        await using var connection = await OpenConnectionAsync(cancellationToken);
        await using var transaction = await connection.BeginTransactionAsync(cancellationToken);

        // Soft delete: the row stays, only marked. "deleted_at IS NULL" = do not delete twice.
        // Soft delete: satır kalır, sadece işaretlenir. "deleted_at IS NULL" = iki kere silme.
        int marked;
        await using (var softDelete = new NpgsqlCommand(
            """
            UPDATE knowledge_documents SET deleted_at = now(), deleted_by = $2
            WHERE name = $1 AND deleted_at IS NULL;
            """, connection, transaction))
        {
            softDelete.Parameters.AddWithValue(name);
            softDelete.Parameters.AddWithValue(deletedBy);
            marked = await softDelete.ExecuteNonQueryAsync(cancellationToken);
        }

        if (marked == 0)
        {
            return false;   // Rolled back when the transaction is disposed. / Transaction dispose edilince geri alınır.
        }

        // The chunks can be created again from the file, so they are really deleted: search stays simple.
        // Parçalar dosyadan yeniden üretilebilir, bu yüzden gerçekten silinir: arama basit kalır.
        await DeleteChunksAsync(connection, transaction, name, cancellationToken);
        await AddEventAsync(connection, transaction, name, KnowledgeDocumentActions.Deleted, deletedBy, null, cancellationToken);

        await transaction.CommitAsync(cancellationToken);
        return true;
    }

    public async Task<bool> RestoreDocumentAsync(string name, IReadOnlyList<KnowledgeChunk> chunks, string restoredBy,
        CancellationToken cancellationToken = default)
    {
        await using var connection = await OpenConnectionAsync(cancellationToken);
        await using var transaction = await connection.BeginTransactionAsync(cancellationToken);

        int restored;
        await using (var undelete = new NpgsqlCommand(
            """
            UPDATE knowledge_documents SET deleted_at = NULL, deleted_by = NULL
            WHERE name = $1 AND deleted_at IS NOT NULL;
            """, connection, transaction))
        {
            undelete.Parameters.AddWithValue(name);
            restored = await undelete.ExecuteNonQueryAsync(cancellationToken);
        }

        if (restored == 0)
        {
            return false;
        }

        await DeleteChunksAsync(connection, transaction, name, cancellationToken);
        await InsertChunksAsync(connection, transaction, chunks, cancellationToken);
        await AddEventAsync(connection, transaction, name, KnowledgeDocumentActions.Restored, restoredBy,
            $"{chunks.Count} chunks", cancellationToken);

        await transaction.CommitAsync(cancellationToken);
        return true;
    }

    public async Task<KnowledgeDocument?> GetDocumentAsync(string name, CancellationToken cancellationToken = default)
    {
        await using var connection = await OpenConnectionAsync(cancellationToken);
        await using var command = new NpgsqlCommand(
            "SELECT name, content, uploaded_by, uploaded_at FROM knowledge_documents WHERE name = $1;", connection);
        command.Parameters.AddWithValue(name);

        await using var reader = await command.ExecuteReaderAsync(cancellationToken);
        if (!await reader.ReadAsync(cancellationToken))
        {
            return null;
        }

        return new KnowledgeDocument(reader.GetString(0), reader.GetFieldValue<byte[]>(1), reader.GetString(2), reader.GetDateTime(3));
    }

    public async Task<IReadOnlyList<KnowledgeDocumentInfo>> ListDocumentsAsync(CancellationToken cancellationToken = default)
    {
        await using var connection = await OpenConnectionAsync(cancellationToken);
        await using var command = new NpgsqlCommand(
            """
            SELECT d.name, d.uploaded_by, d.uploaded_at, octet_length(d.content),
                   (SELECT count(*) FROM knowledge_chunks c WHERE c.source = d.name),
                   d.deleted_by, d.deleted_at
            FROM knowledge_documents d
            ORDER BY d.uploaded_at DESC;
            """, connection);

        var documents = new List<KnowledgeDocumentInfo>();
        await using var reader = await command.ExecuteReaderAsync(cancellationToken);
        while (await reader.ReadAsync(cancellationToken))
        {
            documents.Add(new KnowledgeDocumentInfo(
                reader.GetString(0),
                reader.GetString(1),
                reader.GetDateTime(2),
                reader.GetInt32(3),
                (int)reader.GetInt64(4),
                reader.IsDBNull(5) ? null : reader.GetString(5),
                reader.IsDBNull(6) ? null : reader.GetDateTime(6)));
        }

        return documents;
    }

    public async Task<IReadOnlyList<KnowledgeDocument>> GetActiveDocumentsAsync(CancellationToken cancellationToken = default)
    {
        await using var connection = await OpenConnectionAsync(cancellationToken);
        await using var command = new NpgsqlCommand(
            "SELECT name, content, uploaded_by, uploaded_at FROM knowledge_documents WHERE deleted_at IS NULL;", connection);

        var documents = new List<KnowledgeDocument>();
        await using var reader = await command.ExecuteReaderAsync(cancellationToken);
        while (await reader.ReadAsync(cancellationToken))
        {
            documents.Add(new KnowledgeDocument(
                reader.GetString(0),
                reader.GetFieldValue<byte[]>(1),
                reader.GetString(2),
                reader.GetDateTime(3)));
        }

        return documents;
    }

    public async Task ReplaceAllChunksAsync(IReadOnlyList<KnowledgeChunk> chunks, CancellationToken cancellationToken = default)
    {
        await using var connection = await OpenConnectionAsync(cancellationToken);

        // Delete + insert in one transaction: readers never see a half-empty table.
        // Silme + ekleme tek transaction'da: okuyanlar yarı boş tablo görmez.
        await using var transaction = await connection.BeginTransactionAsync(cancellationToken);

        await using (var delete = new NpgsqlCommand("DELETE FROM knowledge_chunks;", connection, transaction))
        {
            await delete.ExecuteNonQueryAsync(cancellationToken);
        }

        await InsertChunksAsync(connection, transaction, chunks, cancellationToken);
        await transaction.CommitAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<KnowledgeDocumentEvent>> ListEventsAsync(int top, CancellationToken cancellationToken = default)
    {
        await using var connection = await OpenConnectionAsync(cancellationToken);
        await using var command = new NpgsqlCommand(
            """
            SELECT document_name, action, user_id, created_at, details
            FROM knowledge_document_events
            ORDER BY created_at DESC, id DESC
            LIMIT $1;
            """, connection);
        command.Parameters.AddWithValue(top);

        var events = new List<KnowledgeDocumentEvent>();
        await using var reader = await command.ExecuteReaderAsync(cancellationToken);
        while (await reader.ReadAsync(cancellationToken))
        {
            events.Add(new KnowledgeDocumentEvent(
                reader.GetString(0),
                reader.GetString(1),
                reader.GetString(2),
                reader.GetDateTime(3),
                reader.IsDBNull(4) ? null : reader.GetString(4)));
        }

        return events;
    }

    public async Task<IReadOnlyList<KnowledgeSearchResult>> SearchAsync(ReadOnlyMemory<float> queryEmbedding, int top,
        CancellationToken cancellationToken = default)
    {
        await using var connection = await OpenConnectionAsync(cancellationToken);

        // <=> is pgvector's cosine distance: 0 = same meaning, bigger = less related.
        // Deleted documents have no chunks, so no extra filter is needed.
        // <=> pgvector'ün cosine distance operatörü: 0 = aynı anlam, büyüdükçe daha ilgisiz.
        // Silinmiş belgelerin parçası olmadığı için ek filtre gerekmez.
        await using var command = new NpgsqlCommand(
            """
            SELECT source, page, content, embedding <=> $1 AS distance
            FROM knowledge_chunks
            ORDER BY embedding <=> $1
            LIMIT $2;
            """, connection);
        command.Parameters.AddWithValue(new Vector(queryEmbedding));
        command.Parameters.AddWithValue(top);

        var results = new List<KnowledgeSearchResult>();
        await using var reader = await command.ExecuteReaderAsync(cancellationToken);
        while (await reader.ReadAsync(cancellationToken))
        {
            results.Add(new KnowledgeSearchResult(
                reader.GetString(0),
                reader.IsDBNull(1) ? null : reader.GetInt32(1),
                reader.GetString(2),
                reader.GetDouble(3)));
        }

        return results;
    }

    private static async Task DeleteChunksAsync(NpgsqlConnection connection, NpgsqlTransaction transaction, string source,
        CancellationToken cancellationToken)
    {
        // With $1-style parameters each command can hold only one statement.
        // $1 tarzı parametrelerde her komut sadece tek bir ifade içerebilir.
        await using var delete = new NpgsqlCommand("DELETE FROM knowledge_chunks WHERE source = $1;", connection, transaction);
        delete.Parameters.AddWithValue(source);
        await delete.ExecuteNonQueryAsync(cancellationToken);
    }

    private static async Task InsertChunksAsync(NpgsqlConnection connection, NpgsqlTransaction transaction,
        IReadOnlyList<KnowledgeChunk> chunks, CancellationToken cancellationToken)
    {
        foreach (var chunk in chunks)
        {
            // $1..$4 are parameters (no SQL injection). / $1..$4 parametredir (SQL injection yok).
            await using var insert = new NpgsqlCommand(
                "INSERT INTO knowledge_chunks (source, page, content, embedding) VALUES ($1, $2, $3, $4);",
                connection, transaction);
            insert.Parameters.AddWithValue(chunk.Source);
            insert.Parameters.AddWithValue((object?)chunk.Page ?? DBNull.Value);
            insert.Parameters.AddWithValue(chunk.Content);
            insert.Parameters.AddWithValue(new Vector(chunk.Embedding));
            await insert.ExecuteNonQueryAsync(cancellationToken);
        }
    }

    /// <summary>
    /// Writes one audit log line in the same transaction as the change.
    /// Değişiklikle aynı transaction'da bir audit log satırı yazar.
    /// </summary>
    private static async Task AddEventAsync(NpgsqlConnection connection, NpgsqlTransaction transaction, string documentName,
        string action, string userId, string? details, CancellationToken cancellationToken)
    {
        await using var insert = new NpgsqlCommand(
            "INSERT INTO knowledge_document_events (document_name, action, user_id, details) VALUES ($1, $2, $3, $4);",
            connection, transaction);
        insert.Parameters.AddWithValue(documentName);
        insert.Parameters.AddWithValue(action);
        insert.Parameters.AddWithValue(userId);
        insert.Parameters.AddWithValue((object?)details ?? DBNull.Value);
        await insert.ExecuteNonQueryAsync(cancellationToken);
    }

    /// <summary>
    /// Opens a connection; on the first call it also creates the tables.
    /// Bağlantı açar; ilk çağrıda tabloları da oluşturur.
    /// </summary>
    private async Task<NpgsqlConnection> OpenConnectionAsync(CancellationToken cancellationToken)
    {
        var connection = await _dataSource.OpenConnectionAsync(cancellationToken);
        if (_schemaReady)
        {
            return connection;
        }

        await _schemaLock.WaitAsync(cancellationToken);
        try
        {
            if (!_schemaReady)
            {
                await using (var command = new NpgsqlCommand(SchemaSql, connection))
                {
                    await command.ExecuteNonQueryAsync(cancellationToken);
                }

                // Npgsql must learn the "vector" type if the extension was just created.
                // Eklenti yeni oluşturulduysa Npgsql "vector" tipini öğrenmeli.
                await connection.ReloadTypesAsync(cancellationToken);
                _schemaReady = true;
            }
        }
        catch
        {
            await connection.DisposeAsync();
            throw;
        }
        finally
        {
            _schemaLock.Release();
        }

        return connection;
    }
}
