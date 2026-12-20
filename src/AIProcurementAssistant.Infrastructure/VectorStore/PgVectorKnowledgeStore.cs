using AIProcurementAssistant.Application.Abstractions.AI;
using Npgsql;
using Pgvector;

namespace AIProcurementAssistant.Infrastructure.VectorStore;

/// <summary>
/// Stores chunks in PostgreSQL and searches them with pgvector.
/// Parçaları PostgreSQL'de saklar ve pgvector ile arar.
/// </summary>
public class PgVectorKnowledgeStore : IKnowledgeStore
{
    private readonly NpgsqlDataSource _dataSource;

    public PgVectorKnowledgeStore(NpgsqlDataSource dataSource)
    {
        _dataSource = dataSource;
    }

    public async Task ReplaceAllAsync(IReadOnlyList<KnowledgeChunk> chunks, CancellationToken cancellationToken = default)
    {
        await using var connection = await _dataSource.OpenConnectionAsync(cancellationToken);

        // Create the table on first use. 1024 = size of the qwen3-embedding vectors.
        // Tabloyu ilk kullanımda oluştur. 1024 = qwen3-embedding vektörlerinin boyutu.
        await using (var create = new NpgsqlCommand(
            """
            CREATE EXTENSION IF NOT EXISTS vector;
            CREATE TABLE IF NOT EXISTS knowledge_chunks (
                id        serial PRIMARY KEY,
                source    text NOT NULL,
                content   text NOT NULL,
                embedding vector(1024) NOT NULL
            );
            """, connection))
        {
            await create.ExecuteNonQueryAsync(cancellationToken);
        }

        // Npgsql must learn the "vector" type if the extension was just created.
        // Eklenti yeni oluşturulduysa Npgsql "vector" tipini öğrenmeli.
        await connection.ReloadTypesAsync(cancellationToken);

        // Delete + insert in one transaction: readers never see a half-empty table.
        // Silme + ekleme tek transaction'da: okuyanlar yarı boş tablo görmez.
        await using var transaction = await connection.BeginTransactionAsync(cancellationToken);

        await using (var delete = new NpgsqlCommand("DELETE FROM knowledge_chunks;", connection, transaction))
        {
            await delete.ExecuteNonQueryAsync(cancellationToken);
        }

        foreach (var chunk in chunks)
        {
            // $1, $2, $3 are parameters (no SQL injection). / $1, $2, $3 parametredir (SQL injection yok).
            await using var insert = new NpgsqlCommand(
                "INSERT INTO knowledge_chunks (source, content, embedding) VALUES ($1, $2, $3);",
                connection, transaction);
            insert.Parameters.AddWithValue(chunk.Source);
            insert.Parameters.AddWithValue(chunk.Content);
            insert.Parameters.AddWithValue(new Vector(chunk.Embedding));
            await insert.ExecuteNonQueryAsync(cancellationToken);
        }

        await transaction.CommitAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<KnowledgeSearchResult>> SearchAsync(ReadOnlyMemory<float> queryEmbedding, int top,
        CancellationToken cancellationToken = default)
    {
        // <=> is pgvector's cosine distance: 0 = same meaning, bigger = less related.
        // <=> pgvector'ün cosine distance operatörü: 0 = aynı anlam, büyüdükçe daha ilgisiz.
        await using var command = _dataSource.CreateCommand(
            """
            SELECT source, content, embedding <=> $1 AS distance
            FROM knowledge_chunks
            ORDER BY embedding <=> $1
            LIMIT $2;
            """);
        command.Parameters.AddWithValue(new Vector(queryEmbedding));
        command.Parameters.AddWithValue(top);

        var results = new List<KnowledgeSearchResult>();
        await using var reader = await command.ExecuteReaderAsync(cancellationToken);
        while (await reader.ReadAsync(cancellationToken))
        {
            results.Add(new KnowledgeSearchResult(reader.GetString(0), reader.GetString(1), reader.GetDouble(2)));
        }

        return results;
    }
}