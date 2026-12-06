namespace AIProcurementAssistant.Application.DTOs.Categories;

/// <summary>
/// Data needed to create a category.
/// Kategori oluşturmak için gereken veri.
/// </summary>
public record CreateCategoryRequest(string Name, string? Description);