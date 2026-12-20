using AIProcurementAssistant.Application.Abstractions.AI;
using AIProcurementAssistant.Infrastructure.Documents;
using AIProcurementAssistant.Infrastructure.VectorStore;
using Microsoft.Extensions.AI;
using Microsoft.Extensions.DependencyInjection;
using Npgsql;
using OllamaSharp;
using Pgvector.Npgsql;

namespace AIProcurementAssistant.Infrastructure;

/// <summary>
/// Registers AI (Ollama) and vector database (PostgreSQL) services.
/// Yapay zekâ (Ollama) ve vektör veritabanı (PostgreSQL) servislerini kaydeder.
/// </summary>
public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, string ollamaEndpoint,
        string chatModel, string embeddingModel, string ragConnectionString)
    {
        // Local models can be slow, so wait longer than the default 100 seconds.
        // Yerel modeller yavaş olabilir; varsayılan 100 saniyeden uzun bekle.
        var httpClient = new HttpClient
        {
            BaseAddress = new Uri(ollamaEndpoint),
            Timeout = TimeSpan.FromMinutes(5)
        };

        services.AddChatClient(new OllamaApiClient(httpClient, chatModel))
            .ConfigureOptions(options =>
            {
                // Turn off qwen3's "thinking" step: much faster answers.
                // qwen3'ün "düşünme" adımını kapat: çok daha hızlı cevap.
                options.AdditionalProperties ??= new AdditionalPropertiesDictionary();
                options.AdditionalProperties["think"] = false;

                // Ollama uses only 2048 tokens of context by default; the reranker sends 12 passages at once.
                // Ollama varsayılan olarak sadece 2048 token bağlam kullanır; reranker 12 parçayı birden gönderir.
                options.AdditionalProperties["num_ctx"] = 8192;
            });

        // Same Ollama server, a different (embedding) model.
        // Aynı Ollama sunucusu, farklı (embedding) model.
        services.AddEmbeddingGenerator(new OllamaApiClient(httpClient, embeddingModel));

        // One data source for the whole app; it manages the connection pool.
        // Bütün uygulama için tek data source; bağlantı havuzunu o yönetir.
        var dataSourceBuilder = new NpgsqlDataSourceBuilder(ragConnectionString);
        dataSourceBuilder.UseVector();
        services.AddSingleton(dataSourceBuilder.Build());

        services.AddSingleton<IKnowledgeStore, PgVectorKnowledgeStore>();
        services.AddSingleton<IDocumentTextExtractor, DocumentTextExtractor>();

        return services;
    }
}