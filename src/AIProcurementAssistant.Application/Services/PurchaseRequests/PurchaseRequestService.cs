using AIProcurementAssistant.Application.Abstractions.Persistence;
using AIProcurementAssistant.Application.Common;
using AIProcurementAssistant.Application.DTOs.PurchaseRequests;
using AIProcurementAssistant.Domain.Common;
using AIProcurementAssistant.Domain.Entities;
using AIProcurementAssistant.Domain.Enums;

namespace AIProcurementAssistant.Application.Services.PurchaseRequests;

/// <summary>
/// Handles purchase request use cases.
/// Satın alma talebi senaryolarını yönetir.
/// </summary>
public class PurchaseRequestService : IPurchaseRequestService
{
    private readonly IPurchaseRequestRepository _requests;
    private readonly IProductRepository _products;
    private readonly ISupplierRepository _suppliers;
    private readonly IUnitOfWork _unitOfWork;

    /// <summary>
    /// Dependencies are injected by DI.
    /// Bağımlılıklar DI tarafından verilir.
    /// </summary>
    public PurchaseRequestService(IPurchaseRequestRepository requests, IProductRepository products,
        ISupplierRepository suppliers, IUnitOfWork unitOfWork)
    {
        _requests = requests;
        _products = products;
        _suppliers = suppliers;
        _unitOfWork = unitOfWork;
    }

    /// <summary>
    /// Gets the user's own requests.
    /// Kullanıcının kendi taleplerini getirir.
    /// </summary>
    public async Task<IReadOnlyList<PurchaseRequestSummaryDto>> GetMyRequestsAsync(string userId, CancellationToken cancellationToken = default)
    {
        var requests = await _requests.GetByRequesterAsync(userId, cancellationToken);
        return requests.Select(ToSummaryDto).ToList();
    }

    /// <summary>
    /// Gets requests waiting for approval.
    /// Onay bekleyen talepleri getirir.
    /// </summary>
    public async Task<IReadOnlyList<PurchaseRequestSummaryDto>> GetPendingAsync(CancellationToken cancellationToken = default)
    {
        var requests = await _requests.GetPendingAsync(cancellationToken);
        return requests.Select(ToSummaryDto).ToList();
    }

    /// <summary>
    /// Gets a request with its lines. Fails if not found.
    /// Talebi satırlarıyla getirir. Bulamazsa başarısız olur.
    /// </summary>
    public async Task<Result<PurchaseRequestDto>> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        var purchaseRequest = await _requests.GetByIdAsync(id, cancellationToken);
        if (purchaseRequest is null)
        {
            return Result<PurchaseRequestDto>.Failure("Request not found.");
        }

        return Result<PurchaseRequestDto>.Success(ToDto(purchaseRequest));
    }

    /// <summary>
    /// Creates a draft department request with its items in one save. Fails if a product does not exist.
    /// Taslak departman talebini satırlarıyla tek kayıtta oluşturur. Ürün yoksa başarısız olur.
    /// </summary>
    public async Task<Result<int>> CreateAsync(CreatePurchaseRequestRequest request, string userId,
        bool createdByAgent = false, CancellationToken cancellationToken = default)
    {
        if (request.Items.Count == 0)
        {
            return Result<int>.Failure("Add at least one item.");
        }

        try
        {
            // Status is always Draft; the domain decides. / Durum her zaman Draft; Domain karar verir.
            var purchaseRequest = new PurchaseRequest(RequestType.Department, request.Title, request.Justification,
                userId, createdByAgent);

            foreach (var item in request.Items)
            {
                var product = await _products.GetByIdAsync(item.ProductId, cancellationToken);
                if (product is null)
                {
                    return Result<int>.Failure($"Product {item.ProductId} not found.");
                }

                // Price comes from the product, not the UI. / Fiyat UI'dan değil, üründen gelir.
                purchaseRequest.AddItem(product.Id, item.Quantity, product.Name, product.UnitPrice);
            }

            // One save for the request and its items (atomic). / Talep ve satırları için tek kayıt (atomik).
            await _requests.AddAsync(purchaseRequest, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            // Id is set by the database after saving. / Id, kayıttan sonra veritabanı tarafından atanır.
            return Result<int>.Success(purchaseRequest.Id);
        }
        catch (DomainException ex)
        {
            return Result<int>.Failure(ex.Message);
        }
    }

    /// <summary>
    /// Adds a line. Only the owner can add. Price is taken from the product.
    /// Satır ekler. Sadece sahibi ekleyebilir. Fiyat üründen alınır.
    /// </summary>
    public async Task<Result> AddItemAsync(int requestId, AddPurchaseRequestItemRequest request, string userId,
        CancellationToken cancellationToken = default)
    {
        var purchaseRequest = await _requests.GetByIdAsync(requestId, cancellationToken);
        if (purchaseRequest is null)
        {
            return Result.Failure("Request not found.");
        }

        var ownerCheck = EnsureOwner(purchaseRequest, userId);
        if (ownerCheck.IsFailure)
        {
            return ownerCheck;
        }

        var product = await _products.GetByIdAsync(request.ProductId, cancellationToken);
        if (product is null)
        {
            return Result.Failure("Product not found.");
        }

        try
        {
            // Price comes from the product, not the UI. / Fiyat UI'dan değil, üründen gelir.
            purchaseRequest.AddItem(product.Id, request.Quantity, product.Name, product.UnitPrice);
            await _unitOfWork.SaveChangesAsync(cancellationToken);
            return Result.Success();
        }
        catch (DomainException ex)
        {
            return Result.Failure(ex.Message);
        }
    }

    /// <summary>
    /// Removes a line. Only the owner can remove.
    /// Satırı çıkarır. Sadece sahibi çıkarabilir.
    /// </summary>
    public async Task<Result> RemoveItemAsync(int requestId, int productId, string userId,
        CancellationToken cancellationToken = default)
    {
        var purchaseRequest = await _requests.GetByIdAsync(requestId, cancellationToken);
        if (purchaseRequest is null)
        {
            return Result.Failure("Request not found.");
        }

        var ownerCheck = EnsureOwner(purchaseRequest, userId);
        if (ownerCheck.IsFailure)
        {
            return ownerCheck;
        }

        try
        {
            purchaseRequest.RemoveItem(productId);
            await _unitOfWork.SaveChangesAsync(cancellationToken);
            return Result.Success();
        }
        catch (DomainException ex)
        {
            return Result.Failure(ex.Message);
        }
    }

    /// <summary>
    /// Sends the request for approval. Only the owner can submit.
    /// Talebi onaya gönderir. Sadece sahibi gönderebilir.
    /// </summary>
    public async Task<Result> SubmitAsync(int requestId, string userId, CancellationToken cancellationToken = default)
    {
        var purchaseRequest = await _requests.GetByIdAsync(requestId, cancellationToken);
        if (purchaseRequest is null)
        {
            return Result.Failure("Request not found.");
        }

        var ownerCheck = EnsureOwner(purchaseRequest, userId);
        if (ownerCheck.IsFailure)
        {
            return ownerCheck;
        }

        try
        {
            purchaseRequest.Submit();   // Draft + at least one line. / Draft + en az bir satır.
            await _unitOfWork.SaveChangesAsync(cancellationToken);
            return Result.Success();
        }
        catch (DomainException ex)
        {
            return Result.Failure(ex.Message);
        }
    }

    /// <summary>
    /// Approves the request. Status and four-eyes rules are checked by the domain.
    /// Talebi onaylar. Durum ve dört göz kuralını Domain kontrol eder.
    /// </summary>
    public async Task<Result> ApproveAsync(int requestId, string approverId, CancellationToken cancellationToken = default)
    {
        var purchaseRequest = await _requests.GetByIdAsync(requestId, cancellationToken);
        if (purchaseRequest is null)
        {
            return Result.Failure("Request not found.");
        }

        try
        {
            purchaseRequest.Approve(approverId);
            await _unitOfWork.SaveChangesAsync(cancellationToken);
            return Result.Success();
        }
        catch (ConcurrencyException)
        {
            return Result.Failure("This request was updated by someone else. Please reload and try again.");
        }
    }

    /// <summary>
    /// Rejects the request with a reason. Rules are checked by the domain.
    /// Talebi sebep belirterek reddeder. Kuralları Domain kontrol eder.
    /// </summary>
    public async Task<Result> RejectAsync(int requestId, RejectPurchaseRequestRequest request, string approverId,
        CancellationToken cancellationToken = default)
    {
        var purchaseRequest = await _requests.GetByIdAsync(requestId, cancellationToken);
        if (purchaseRequest is null)
        {
            return Result.Failure("Request not found.");
        }

        try
        {
            purchaseRequest.Reject(approverId, request.Reason);
            await _unitOfWork.SaveChangesAsync(cancellationToken);
            return Result.Success();
        }
        catch (ConcurrencyException)
        {
            return Result.Failure("This request was updated by someone else. Please reload and try again.");
        }
    }

    /// <summary>
    /// Returns a failure if the user is not the owner.
    /// Kullanıcı talebin sahibi değilse başarısız sonuç döner.
    /// </summary>
    private static Result EnsureOwner(PurchaseRequest purchaseRequest, string userId)
    {
        return purchaseRequest.RequestedBy == userId
            ? Result.Success()
            : Result.Failure("You can only modify your own requests.");
    }

    /// <summary>
    /// Maps a request to a list DTO.
    /// Talebi liste DTO'suna çevirir.
    /// </summary>
    private static PurchaseRequestSummaryDto ToSummaryDto(PurchaseRequest r) => new(
        r.Id, r.Type, r.Title, r.Status, r.TotalAmount, r.Items.Count, r.CreatedByAgent, r.CreatedAt);

    /// <summary>
    /// Maps a request to a detail DTO with lines.
    /// Talebi satırlarıyla birlikte detay DTO'suna çevirir.
    /// </summary>
    private static PurchaseRequestDto ToDto(PurchaseRequest r) => new(
        r.Id, r.Type, r.Title, r.Justification, r.RequestedBy, r.Status, r.SupplierId, r.CreatedByAgent,
        r.CreatedAt, r.SubmittedAt, r.DecidedBy, r.DecidedAt, r.RejectionReason,
        r.OrderedBy, r.OrderedAt, r.ReceivedBy, r.ReceivedAt, r.FulfilledBy, r.FulfilledAt,
        r.TotalAmount, r.OrderedTotalAmount,
        r.Items.Select(i => new PurchaseRequestItemDto(
            i.ProductId, i.ProductName, i.Quantity, i.UnitPrice, i.LineTotal,
            i.OrderedUnitPrice, i.OrderedLineTotal)).ToList());

}