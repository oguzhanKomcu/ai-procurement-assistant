using AIProcurementAssistant.Domain.Common;

namespace AIProcurementAssistant.Domain.Entities;

public class SupplierProduct : BaseEntity
{
    /// <summary>
    /// For EF Core only. Cannot be called from code.
    /// Sadece EF Core için. Kod içinden çağrılamaz.
    /// </summary>
    private SupplierProduct() { }

    /// <summary>
    /// Creates a catalog entry. Only Supplier can call this.
    /// Katalog kaydı oluşturur. Sadece Supplier çağırabilir.
    /// </summary>
    internal SupplierProduct(int productId, decimal price, int leadTimeDays)
    {
        ValidateProductId(productId);
        ValidatePrice(price);
        ValidateLeadTimeDays(leadTimeDays);

        ProductId = productId;
        Price = price;
        LeadTimeDays = leadTimeDays;
    }

    public int SupplierId { get; private set; }
    public Supplier Supplier { get; private set; } = null!;
    public int ProductId { get; private set; }
    public Product Product { get; private set; } = null!;
    public decimal Price { get; private set; }
    public int LeadTimeDays { get; private set; }

    /// <summary>
    /// Updates the price. Only Supplier can call this.
    /// Fiyatı günceller. Sadece Supplier çağırabilir.
    /// </summary>
    internal void UpdatePrice(decimal price)
    {
        ValidatePrice(price);
        Price = price;
    }

    private static void ValidateProductId(int productId)
    {
        if (productId <= 0)
            throw new DomainException("Product id must be greater than zero.");
    }

    private static void ValidatePrice(decimal price)
    {
        if (price <= 0)
            throw new DomainException("Price must be greater than zero.");
    }

    private static void ValidateLeadTimeDays(int leadTimeDays)
    {
        if (leadTimeDays < 0)
            throw new DomainException("Lead time cannot be negative.");
    }
}