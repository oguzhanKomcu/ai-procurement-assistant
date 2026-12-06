using AIProcurementAssistant.Domain.Common;
using AIProcurementAssistant.Domain.Enums;

namespace AIProcurementAssistant.Domain.Entities;

public class Product : BaseEntity
{
    private readonly List<StockMovement> _movements = new();

    /// <summary>
    /// For EF Core only. Cannot be called from code.
    /// Sadece EF Core için. Kod içinden çağrılamaz.
    /// </summary>
    private Product() { }

    /// <summary>
    /// Creates a new product. Stock starts at 0.
    /// Yeni ürün oluşturur. Stok 0'dan başlar.
    /// </summary>
    public Product(string name, string sku, decimal unitPrice, int minimumStock, int categoryId)
    {
        ValidateName(name);
        ValidateSku(sku);
        ValidateUnitPrice(unitPrice);
        ValidateMinimumStock(minimumStock);
        ValidateCategoryId(categoryId);

        Name = name;
        Sku = sku;
        UnitPrice = unitPrice;
        MinimumStock = minimumStock;
        CategoryId = categoryId;
    }

    public string Name { get; private set; } = null!;
    public string Sku { get; private set; } = null!;
    public decimal UnitPrice { get; private set; }
    public int CurrentStock { get; private set; }
    public int MinimumStock { get; private set; }
    public int CategoryId { get; private set; }
    public Category Category { get; private set; } = null!;
    public IReadOnlyCollection<StockMovement> Movements => _movements.AsReadOnly();
    public bool IsCritical => CurrentStock <= MinimumStock;

    /// <summary>
    /// Adds stock and records an inbound movement.
    /// Stok girişi yapar ve giriş hareketi kaydeder.
    /// </summary>
    public void IncreaseStock(int quantity, string? description = null)
    {
        var movement = new StockMovement(quantity, MovementType.Inbound, description);
        _movements.Add(movement);
        CurrentStock += quantity;
    }

    /// <summary>
    /// Removes stock and records an outbound movement. Throws if stock is insufficient.
    /// Stok çıkışı yapar ve çıkış hareketi kaydeder. Stok yetersizse hata fırlatır.
    /// </summary>
    public void DecreaseStock(int quantity, string? description = null)
    {
        if (CurrentStock < quantity)
            throw new DomainException($"Insufficient stock. Available: {CurrentStock}, requested: {quantity}.");

        var movement = new StockMovement(quantity, MovementType.Outbound, description);
        _movements.Add(movement);
        CurrentStock -= quantity;
    }

    /// <summary>
    /// Updates name, unit price, minimum stock and category.
    /// Ad, birim fiyat, minimum stok ve kategoriyi günceller.
    /// </summary>
    public void UpdateDetails(string name, decimal unitPrice, int minimumStock, int categoryId)
    {
        ValidateName(name);
        ValidateUnitPrice(unitPrice);
        ValidateMinimumStock(minimumStock);
        ValidateCategoryId(categoryId);

        Name = name;
        UnitPrice = unitPrice;
        MinimumStock = minimumStock;
        CategoryId = categoryId;
    }

    /// <summary>
    /// Throws if the name is empty.
    /// Ad boşsa hata fırlatır.
    /// </summary>
    private static void ValidateName(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new DomainException("Product name cannot be empty.");
    }

    /// <summary>
    /// Throws if the SKU is empty.
    /// SKU boşsa hata fırlatır.
    /// </summary>
    private static void ValidateSku(string sku)
    {
        if (string.IsNullOrWhiteSpace(sku))
            throw new DomainException("SKU cannot be empty.");
    }

    /// <summary>
    /// Throws if the unit price is negative.
    /// Birim fiyat negatifse hata fırlatır.
    /// </summary>
    private static void ValidateUnitPrice(decimal unitPrice)
    {
        if (unitPrice < 0)
            throw new DomainException("Unit price cannot be negative.");
    }

    /// <summary>
    /// Throws if the minimum stock is negative.
    /// Minimum stok negatifse hata fırlatır.
    /// </summary>
    private static void ValidateMinimumStock(int minimumStock)
    {
        if (minimumStock < 0)
            throw new DomainException("Minimum stock cannot be negative.");
    }

    /// <summary>
    /// Throws if the category ID is not a positive integer.
    /// Kategori ID'si pozitif bir tamsayı değilse hata fırlatır.
    /// </summary>
    private static void ValidateCategoryId(int categoryId)
    {
        if (categoryId <= 0)
            throw new DomainException("Category ID must be a positive integer.");
    }
}