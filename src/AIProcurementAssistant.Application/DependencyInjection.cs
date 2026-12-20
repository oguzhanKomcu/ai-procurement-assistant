using AIProcurementAssistant.Application.Services.Assistant;
using AIProcurementAssistant.Application.Services.Categories;
using AIProcurementAssistant.Application.Services.Knowledge;
using AIProcurementAssistant.Application.Services.Products;
using AIProcurementAssistant.Application.Services.PurchaseRequests;
using Microsoft.Extensions.DependencyInjection;

namespace AIProcurementAssistant.Application;

/// <summary>
/// Registers application services.
/// Uygulama servislerini kaydeder.
/// </summary>
public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddScoped<IKnowledgeReranker, LlmKnowledgeReranker>();
        services.AddScoped<IKnowledgeService, KnowledgeService>();
        services.AddScoped<IAssistantService, AssistantService>();
        services.AddScoped<ICategoryService, CategoryService>();
        services.AddScoped<IProductService, ProductService>();
        services.AddScoped<IPurchaseRequestService, PurchaseRequestService>();
        return services;
    }
}