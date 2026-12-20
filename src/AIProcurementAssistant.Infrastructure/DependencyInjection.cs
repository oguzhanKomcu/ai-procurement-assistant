using Microsoft.Extensions.AI;
using Microsoft.Extensions.DependencyInjection;
using OllamaSharp;


namespace AIProcurementAssistant.Infrastructure;


public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, string ollamaEndpoint, string ollamaModel)
    {
        // Local models can be slow, so wait longer than the default 100 seconds.
        // Yerel modeller yavaş olabilir; varsayılan 100 saniyeden uzun bekle.
        var httpClient = new HttpClient
        {
            BaseAddress = new Uri(ollamaEndpoint),
            Timeout = TimeSpan.FromMinutes(5)
        };

        services.AddChatClient(new OllamaApiClient(httpClient, ollamaModel))
            .ConfigureOptions(options =>
            {
                // Turn off qwen3's "thinking" step: much faster answers.
                // qwen3'ün "düşünme" adımını kapat: çok daha hızlı cevap.
                options.AdditionalProperties ??= new AdditionalPropertiesDictionary();
                options.AdditionalProperties["think"] = false;
            });

        return services;
    }
}