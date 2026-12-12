using AIProcurementAssistant.Domain.Common;
using AIProcurementAssistant.Domain.Enums;

namespace AIProcurementAssistant.Domain.Entities;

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
    /// Creates a new request. Always starts as Draft.
    /// Yeni talep oluşturur. Her zaman Draft olarak başlar.
    /// </summary>
    public PurchaseRequest(string title, string justification, string requestedBy,
        int? supplierId = null, bool createdByAgent = false)
    {
        ValidateRequired(title, "Title");
        ValidateRequired(justification, "Justification");
        ValidateRequired(requestedBy, "Requester");
        ValidateSupplierId(supplierId);

        Title = title;
        Justification = justification;
        RequestedBy = requestedBy;
        SupplierId = supplierId;
        CreatedByAgent = createdByAgent;

        // Durum dışarıdan alınmaz. Agent dahil herkes Draft ile başlar.
        Status = PurchaseRequestStatus.Draft;
    }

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
    /// Current status. Changes only via Submit, Approve, Reject.
    /// Güncel durum. Sadece Submit, Approve, Reject ile değişir.
    /// </summary>
    public PurchaseRequestStatus Status { get; private set; }

    /// <summary>
    /// Optional supplier id.
    /// İsteğe bağlı tedarikçi Id'si.
    /// </summary>
    public int? SupplierId { get; private set; }

    /// <summary>
    /// Supplier navigation. Null if not selected.
    /// Tedarikçi bağlantısı. Seçilmediyse null.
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
    /// Adds a line. Only in Draft. Throws if the product is already added.
    /// Satır ekler. Sadece Draft durumunda. Ürün zaten eklenmişse hata fırlatır.
    /// </summary>
    public void AddItem(int productId, int quantity, string productName, decimal unitPrice)
    {
        EnsureStatus(PurchaseRequestStatus.Draft);

        if (_items.Any(i => i.ProductId == productId))
            throw new DomainException($"Product {productId} is already in this request.");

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
            throw new DomainException("Cannot submit a request with no items.");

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
    /// Throws if the request is not in the expected status.
    /// Talep beklenen durumda değilse hata fırlatır.
    /// </summary>
    private void EnsureStatus(PurchaseRequestStatus expected)
    {
        if (Status != expected)
            throw new DomainException($"This action requires status {expected}, but the request is {Status}.");
    }

    /// <summary>
    /// Throws if the approver is the requester (four-eyes rule).
    /// Karar veren kişi talebi açan kişiyse hata fırlatır (dört göz kuralı).
    /// </summary>
    private void EnsureNotRequester(string approverId)
    {
        ValidateRequired(approverId, "Approver");

        if (approverId == RequestedBy)
            throw new DomainException("You cannot approve or reject your own request.");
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
            throw new DomainException($"{fieldName} cannot be empty.");
    }

    /// <summary>
    /// Throws if a supplier id is given but not positive.
    /// Tedarikçi Id'si verilmiş ama pozitif değilse hata fırlatır.
    /// </summary>
    private static void ValidateSupplierId(int? supplierId)
    {
        if (supplierId.HasValue && supplierId.Value <= 0)
            throw new DomainException("Supplier id must be greater than zero.");
    }
}