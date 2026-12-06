namespace AIProcurementAssistant.Application.DTOs.Categories;

/// <summary>
/// Data needed to update a category. Id comes from the URL.
/// Kategori güncellemek için gereken veri. Id URL'den gelir.
/// </summary>
public record UpdateCategoryRequest(string Name, string? Description);