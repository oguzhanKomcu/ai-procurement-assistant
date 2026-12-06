using AIProcurementAssistant.Domain.Common;

namespace AIProcurementAssistant.Domain.Entities;

public class Supplier : BaseEntity
{
    private readonly List<SupplierProduct> _products = new();

    /// <summary>
    /// For EF Core only. Cannot be called from code.
    /// Sadece EF Core için. Kod içinden çağrılamaz.
    /// </summary>
    private Supplier() { }

    /// <summary>
    /// Creates a new supplier with an empty catalog.
    /// Boş kataloglu yeni bir tedarikçi oluşturur.
    /// </summary>
    public Supplier(string name, string taxNumber, string email, string? phone = null)
    {
        ValidateName(name);
        ValidateTaxNumber(taxNumber);
        ValidateEmail(email);

        Name = name;
        TaxNumber = taxNumber;
        Email = email;
        Phone = phone;
    }

    public string Name { get; private set; } = null!;
    public string TaxNumber { get; private set; } = null!;
    public string Email { get; private set; } = null!;
    public string? Phone { get; private set; }
    public IReadOnlyCollection<SupplierProduct> Products => _products.AsReadOnly();

    /// <summary>
    /// Updates name, email and phone. Tax number cannot be changed.
    /// Ad, e-posta ve telefonu günceller. Vergi numarası değiştirilemez.
    /// </summary>
    public void UpdateDetails(string name, string email, string? phone = null)
    {
        ValidateName(name);
        ValidateEmail(email);

        Name = name;
        Email = email;
        Phone = phone;
    }

    /// <summary>
    /// Adds a product to the catalog. Throws if it is already in the catalog.
    /// Kataloğa ürün ekler. Ürün zaten katalogdaysa hata fırlatır.
    /// </summary>
    public void AddProduct(int productId, decimal price, int leadTimeDays)
    {
        if (_products.Any(p => p.ProductId == productId))
            throw new DomainException($"Product {productId} is already in this supplier's catalog.");

        var supplierProduct = new SupplierProduct(productId, price, leadTimeDays);
        _products.Add(supplierProduct);
    }

    /// <summary>
    /// Updates the price of a product in the catalog.
    /// Katalogdaki bir ürünün fiyatını günceller.
    /// </summary>
    public void UpdateProductPrice(int productId, decimal price)
    {
        var supplierProduct = GetProduct(productId);
        supplierProduct.UpdatePrice(price);
    }

    /// <summary>
    /// Removes a product from the catalog.
    /// Ürünü katalogdan çıkarır.
    /// </summary>
    public void RemoveProduct(int productId)
    {
        var supplierProduct = GetProduct(productId);
        _products.Remove(supplierProduct);
    }

    /// <summary>
    /// Finds a product in the catalog. Throws if not found.
    /// Katalogda ürünü bulur. Bulamazsa hata fırlatır.
    /// </summary>
    private SupplierProduct GetProduct(int productId)
    {
        return _products.FirstOrDefault(p => p.ProductId == productId)
            ?? throw new DomainException($"Product {productId} is not in this supplier's catalog.");
    }

    private static void ValidateName(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new DomainException("Supplier name cannot be empty.");
    }

    private static void ValidateTaxNumber(string taxNumber)
    {
        if (string.IsNullOrWhiteSpace(taxNumber))
            throw new DomainException("Tax number cannot be empty.");
    }

    private static void ValidateEmail(string email)
    {
        if (string.IsNullOrWhiteSpace(email) || !email.Contains('@'))
            throw new DomainException("A valid email address is required.");
    }
}