using AIProcurementAssistant.Domain.Common;



namespace AIProcurementAssistant.Domain.Entities;

public class PurchaseRequestItem : BaseEntity
{
    /// <summary>
    /// For EF Core only. Cannot be called from code.
    /// Sadece EF Core için. Kod içinden çağrılamaz.
    /// </summary>
    private PurchaseRequestItem() { }

    /// <summary>
    /// Creates a request line. Only PurchaseRequest can call this.
    /// Talep satırı oluşturur. Sadece PurchaseRequest çağırabilir.
    /// </summary>
    internal PurchaseRequestItem(int productId, int quantity, string productName, decimal unitPrice)
    {
        ValidateProductId(productId);
        ValidateQuantity(quantity);
        ValidateUnitPrice(unitPrice);
        ValidateProductName(productName);

        ProductId = productId;
        Quantity = quantity;
        ProductName = productName;
        UnitPrice = unitPrice; // Snapshot: ürünün fiyatı sonradan değişse de bu değer değişmez.
    }

    /// <summary>
    /// Id of the parent request. Set by EF Core.
    /// Bağlı olduğu talebin Id'si. EF Core doldurur.
    /// </summary>
    public int PurchaseRequestId { get; private set; }

    /// <summary>
    /// Id of the requested product.
    /// Talep edilen ürünün Id'si.
    /// </summary>
    public int ProductId { get; private set; }

    /// <summary>
    /// Product navigation.
    /// Ürün bağlantısı.
    /// </summary>
    public Product Product { get; private set; } = null!;

    /// <summary>
    /// Requested quantity. Must be greater than zero.
    /// Talep edilen miktar. Sıfırdan büyük olmalı.
    /// </summary>
    public int Quantity { get; private set; }

    /// <summary>
    /// Product name at request time (snapshot).
    /// Talep anındaki ürün adı (kopya).
    /// </summary>
    public string ProductName { get; private set; } = null!;
    /// <summary>
    /// Unit price at request time (snapshot).
    /// Talep anındaki birim fiyat (kopya).
    /// </summary>
    public decimal UnitPrice { get; private set; }

    /// <summary>
    /// Quantity × unit price. Calculated, not stored.
    /// Miktar × birim fiyat. Hesaplanır, saklanmaz.
    /// </summary>
    public decimal LineTotal => Quantity * UnitPrice;

    /// <summary>
    /// Real price from the chosen supplier. Set when the order is placed; null before.
    /// Seçilen tedarikçinin gerçek fiyatı. Sipariş verilince dolar; öncesinde null.
    /// </summary>
    public decimal? OrderedUnitPrice { get; private set; }

    /// <summary>
    /// Ordered price × quantity. Null before ordering.
    /// Sipariş fiyatı × adet. Sipariş öncesinde null.
    /// </summary>
    public decimal? OrderedLineTotal => OrderedUnitPrice * Quantity;

    /// <summary>
    /// Stores the supplier price. Called only by PurchaseRequest.PlaceOrder.
    /// Tedarikçi fiyatını kaydeder. Sadece PurchaseRequest.PlaceOrder çağırır.
    /// </summary>
    internal void SetOrderedUnitPrice(decimal price)
    {
        ValidateUnitPrice(price);
        OrderedUnitPrice = price;
    }

    /// <summary>
    /// Throws if the product id is not positive.
    /// Ürün Id'si pozitif değilse hata fırlatır.
    /// </summary>
    private static void ValidateProductId(int productId)
    {
        if (productId <= 0)
        { 
            throw new ArgumentOutOfRangeException(nameof(productId));
        }
    }

    /// <summary>
    /// Throws if the quantity is not positive.
    /// Miktar pozitif değilse hata fırlatır.
    /// </summary>
    private static void ValidateQuantity(int quantity)
    {
        if (quantity <= 0)
        {
            throw new DomainException("Quantity must be greater than zero.");
        }
    }

    /// <summary>
    /// Throws if the product name is empty.
    /// Ürün adı boşsa hata fırlatır.
    /// </summary>
    private static void ValidateProductName(string productName)
    {
        if (string.IsNullOrWhiteSpace(productName))
        {
            throw new DomainException("Product name is required.");
        }
    }

    /// <summary>
    /// Throws if the unit price is negative.
    /// Birim fiyat negatifse hata fırlatır.
    /// </summary>
    private static void ValidateUnitPrice(decimal unitPrice)
    {
        if (unitPrice < 0)
        {
            throw new DomainException("Unit price cannot be negative.");
        }
    }
}