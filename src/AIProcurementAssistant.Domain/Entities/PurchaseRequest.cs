using AIProcurementAssistant.Domain.Common;
using AIProcurementAssistant.Domain.Enums;

namespace AIProcurementAssistant.Domain.Entities;

/// <summary>
/// A purchase request from a department or from the purchasing team (stock refill).
/// Flow: Draft → Submitted → Approved → Ordered → Received, or Approved → Fulfilled (from stock), or Submitted → Rejected.
/// Departmandan veya satın alma ekibinden (stok yenileme) gelen satın alma talebi.
/// </summary>
public class PurchaseRequest : BaseEntity
{
    // Talep satırları. Dışarıdan sadece Items ile okunur.
    private readonly List<PurchaseRequestItem> _items = new();

    /// <summary>
    /// For EF Core only. Cannot be called from code.
    /// Sadece EF Core için. Kod içinden çağrılamaz.
    /// </summary>
    private PurchaseRequest() { }

    /// <summary>
    /// Creates a new request. Always starts as Draft. The supplier is chosen later by purchasing (PlaceOrder).
    /// Yeni talep oluşturur. Her zaman Draft olarak başlar. Tedarikçiyi sonra satın alma seçer (PlaceOrder).
    /// </summary>
    public PurchaseRequest(RequestType type, string title, string justification, string requestedBy,
        bool createdByAgent = false)
    {
        if (!Enum.IsDefined(type))
        {
            throw new DomainException($"Unknown request type: {type}.");
        }

        ValidateRequired(title, "Title");
        ValidateRequired(justification, "Justification");
        ValidateRequired(requestedBy, "Requester");

        Type = type;
        Title = title;
        Justification = justification;
        RequestedBy = requestedBy;
        CreatedByAgent = createdByAgent;

        // Durum dışarıdan alınmaz. Agent dahil herkes Draft ile başlar.
        Status = PurchaseRequestStatus.Draft;
    }

    /// <summary>
    /// Department need or stock replenishment.
    /// Departman ihtiyacı veya stok yenileme.
    /// </summary>
    public RequestType Type { get; private set; }

    /// <summary>
    /// Short title of the request.
    /// Talebin kısa başlığı.
    /// </summary>
    public string Title { get; private set; } = null!;

    /// <summary>
    /// Why the purchase is needed.
    /// Satın almanın gerekçesi.
    /// </summary>
    public string Justification { get; private set; } = null!;

    /// <summary>
    /// Id of the user who created the request.
    /// Talebi oluşturan kullanıcının Id'si.
    /// </summary>
    public string RequestedBy { get; private set; } = null!;

    /// <summary>
    /// Current status. Changes only via the workflow methods.
    /// Güncel durum. Sadece akış metotlarıyla değişir.
    /// </summary>
    public PurchaseRequestStatus Status { get; private set; }

    /// <summary>
    /// Supplier chosen by purchasing when ordering. Null before Ordered.
    /// Sipariş verilirken satın almanın seçtiği tedarikçi. Ordered öncesinde null.
    /// </summary>
    public int? SupplierId { get; private set; }

    /// <summary>
    /// Supplier navigation. Null if not ordered yet.
    /// Tedarikçi bağlantısı. Henüz sipariş verilmediyse null.
    /// </summary>
    public Supplier? Supplier { get; private set; }

    /// <summary>
    /// True if created by the AI agent.
    /// AI agent oluşturduysa true.
    /// </summary>
    public bool CreatedByAgent { get; private set; }

    /// <summary>
    /// When the request was submitted.
    /// Talebin onaya gönderildiği zaman.
    /// </summary>
    public DateTime? SubmittedAt { get; private set; }

    /// <summary>
    /// Id of the approver or rejecter.
    /// Onaylayan veya reddeden kişinin Id'si.
    /// </summary>
    public string? DecidedBy { get; private set; }

    /// <summary>
    /// When the decision was made.
    /// Kararın verildiği zaman.
    /// </summary>
    public DateTime? DecidedAt { get; private set; }

    /// <summary>
    /// Reason for rejection.
    /// Red sebebi.
    /// </summary>
    public string? RejectionReason { get; private set; }

    /// <summary>
    /// Id of the purchasing user who placed the order.
    /// Siparişi veren satın alma kullanıcısının Id'si.
    /// </summary>
    public string? OrderedBy { get; private set; }

    /// <summary>
    /// When the order was placed.
    /// Siparişin verildiği zaman.
    /// </summary>
    public DateTime? OrderedAt { get; private set; }

    /// <summary>
    /// Id of the user who received the goods.
    /// Malları teslim alan kullanıcının Id'si.
    /// </summary>
    public string? ReceivedBy { get; private set; }

    /// <summary>
    /// When the goods arrived.
    /// Malların teslim alındığı zaman.
    /// </summary>
    public DateTime? ReceivedAt { get; private set; }

    /// <summary>
    /// Id of the user who gave the items from stock.
    /// Ürünleri depodan veren kullanıcının Id'si.
    /// </summary>
    public string? FulfilledBy { get; private set; }

    /// <summary>
    /// When the items were given from stock.
    /// Ürünlerin depodan verildiği zaman.
    /// </summary>
    public DateTime? FulfilledAt { get; private set; }

    /// <summary>
    /// Request lines. Read-only.
    /// Talep satırları. Sadece okunabilir.
    /// </summary>
    public IReadOnlyCollection<PurchaseRequestItem> Items => _items.AsReadOnly();

    /// <summary>
    /// Sum of all line totals. Calculated, not stored.
    /// Satır toplamlarının toplamı. Hesaplanır, saklanmaz.
    /// </summary>
    public decimal TotalAmount => _items.Sum(i => i.LineTotal);

    /// <summary>
    /// Real total with supplier prices. Null before ordering.
    /// Tedarikçi fiyatlarıyla gerçek toplam. Sipariş öncesinde null.
    /// </summary>
    public decimal? OrderedTotalAmount
    {
        get
        {
            // No order yet, so there is no real price. / Henüz sipariş yok, gerçek fiyat da yok.
            if (Status != PurchaseRequestStatus.Ordered && Status != PurchaseRequestStatus.Received)
            {
                return null;
            }

            decimal total = 0;
            foreach (var item in _items)
            {
                if (item.OrderedLineTotal.HasValue)
                {
                    total += item.OrderedLineTotal.Value;
                }
            }

            return total;
        }
    }

    /// <summary>
    /// Adds a line. Only in Draft. Throws if the product is already added.
    /// Satır ekler. Sadece Draft durumunda. Ürün zaten eklenmişse hata fırlatır.
    /// </summary>
    public void AddItem(int productId, int quantity, string productName, decimal unitPrice)
    {
        EnsureStatus(PurchaseRequestStatus.Draft);

        if (_items.Any(i => i.ProductId == productId))
        {
            throw new DomainException($"Product {productId} is already in this request.");
        }

        _items.Add(new PurchaseRequestItem(productId, quantity, productName, unitPrice));
    }

    /// <summary>
    /// Removes a line. Only in Draft.
    /// Satırı çıkarır. Sadece Draft durumunda.
    /// </summary>
    public void RemoveItem(int productId)
    {
        EnsureStatus(PurchaseRequestStatus.Draft);
        _items.Remove(GetItem(productId));
    }

    /// <summary>
    /// Sends the request for approval. Needs at least one line.
    /// Talebi onaya gönderir. En az bir satır olmalı.
    /// </summary>
    public void Submit()
    {
        EnsureStatus(PurchaseRequestStatus.Draft);

        if (_items.Count == 0)
        {
            throw new DomainException("Cannot submit a request with no items.");
        }

        Status = PurchaseRequestStatus.Submitted;
        SubmittedAt = DateTime.UtcNow;
    }

    /// <summary>
    /// Approves the request. The requester cannot approve it.
    /// Talebi onaylar. Talebi açan kişi onaylayamaz.
    /// </summary>
    public void Approve(string approverId)
    {
        EnsureStatus(PurchaseRequestStatus.Submitted);
        EnsureNotRequester(approverId);

        Status = PurchaseRequestStatus.Approved;
        DecidedBy = approverId;
        DecidedAt = DateTime.UtcNow;
    }

    /// <summary>
    /// Rejects the request. A reason is required.
    /// Talebi reddeder. Sebep zorunludur.
    /// </summary>
    public void Reject(string approverId, string reason)
    {
        EnsureStatus(PurchaseRequestStatus.Submitted);
        EnsureNotRequester(approverId);
        ValidateRequired(reason, "Rejection reason");

        Status = PurchaseRequestStatus.Rejected;
        DecidedBy = approverId;
        DecidedAt = DateTime.UtcNow;
        RejectionReason = reason;
    }

    /// <summary>
    /// Purchasing chooses the supplier and places the order. Only after approval.
    /// The supplier must sell every item; its prices are stored on the lines.
    /// Satın alma tedarikçiyi seçer ve siparişi verir. Sadece onaydan sonra.
    /// Tedarikçi her ürünü satmalı; fiyatları satırlara yazılır.
    /// </summary>
    /// <param name="supplierPrices">Product id → this supplier's price (from SupplierProduct). / Ürün Id → bu tedarikçinin fiyatı.</param>
    public void PlaceOrder(int supplierId, string buyerId, IReadOnlyDictionary<int, decimal> supplierPrices)
    {
        EnsureStatus(PurchaseRequestStatus.Approved);
        ValidateRequired(buyerId, "Buyer");

        if (supplierId <= 0)
        {
            throw new DomainException("Supplier id must be greater than zero.");
        }

        // Check every line first, then change anything. / Önce tüm satırları kontrol et, sonra değiştir.
        var missing = _items.Where(i => !supplierPrices.ContainsKey(i.ProductId)).ToList();
        if (missing.Count > 0)
        {
            var names = string.Join(", ", missing.Select(i => i.ProductName));
            throw new DomainException($"This supplier does not sell: {names}.");
        }

        foreach (var item in _items)
        {
            item.SetOrderedUnitPrice(supplierPrices[item.ProductId]);
        }

        Status = PurchaseRequestStatus.Ordered;
        SupplierId = supplierId;
        OrderedBy = buyerId;
        OrderedAt = DateTime.UtcNow;
    }

    /// <summary>
    /// Marks the goods as arrived. Only after ordering. The stock increase for replenishment is done by the service.
    /// Malları teslim alındı olarak işaretler. Sadece siparişten sonra. Stok yenilemede stok artışını servis yapar.
    /// </summary>
    public void MarkReceived(string receiverId)
    {
        EnsureStatus(PurchaseRequestStatus.Ordered);
        ValidateRequired(receiverId, "Receiver");

        Status = PurchaseRequestStatus.Received;
        ReceivedBy = receiverId;
        ReceivedAt = DateTime.UtcNow;
    }

    /// <summary>
    /// Gives the items from warehouse stock instead of buying. Department requests only, after approval.
    /// The stock decrease is done by the service.
    /// Satın almak yerine ürünleri depodan verir. Sadece departman talepleri, onaydan sonra.
    /// Stok düşüşünü servis yapar.
    /// </summary>
    public void FulfillFromStock(string fulfilledBy)
    {
        EnsureStatus(PurchaseRequestStatus.Approved);
        ValidateRequired(fulfilledBy, "Fulfilled by");

        if (Type != RequestType.Department)
        {
            throw new DomainException("Only department requests can be fulfilled from stock.");
        }

        Status = PurchaseRequestStatus.Fulfilled;
        FulfilledBy = fulfilledBy;
        FulfilledAt = DateTime.UtcNow;
    }

    /// <summary>
    /// Throws if the request is not in the expected status.
    /// Talep beklenen durumda değilse hata fırlatır.
    /// </summary>
    private void EnsureStatus(PurchaseRequestStatus expected)
    {
        if (Status != expected)
        {
            throw new DomainException($"This action requires status {expected}, but the request is {Status}.");
        }
    }

    /// <summary>
    /// Throws if the approver is the requester (four-eyes rule).
    /// Karar veren kişi talebi açan kişiyse hata fırlatır (dört göz kuralı).
    /// </summary>
    private void EnsureNotRequester(string approverId)
    {
        ValidateRequired(approverId, "Approver");

        if (approverId == RequestedBy)
        {
            throw new DomainException("You cannot approve or reject your own request.");
        }
    }

    /// <summary>
    /// Finds a line by product. Throws if not found.
    /// Ürüne göre satırı bulur. Bulamazsa hata fırlatır.
    /// </summary>
    private PurchaseRequestItem GetItem(int productId)
    {
        return _items.FirstOrDefault(i => i.ProductId == productId)
            ?? throw new DomainException($"Product {productId} is not in this request.");
    }

    /// <summary>
    /// Throws if the text is empty.
    /// Metin boşsa hata fırlatır.
    /// </summary>
    private static void ValidateRequired(string value, string fieldName)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            throw new DomainException($"{fieldName} cannot be empty.");
        }
    }
}
