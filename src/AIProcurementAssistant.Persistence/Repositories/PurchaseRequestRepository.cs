using AIProcurementAssistant.Application.Abstractions.Persistence;
using AIProcurementAssistant.Domain.Entities;
using AIProcurementAssistant.Domain.Enums;
using AIProcurementAssistant.Persistence.Context;
using Microsoft.EntityFrameworkCore;

namespace AIProcurementAssistant.Persistence.Repositories;

public class PurchaseRequestRepository : Repository<PurchaseRequest>, IPurchaseRequestRepository
{
    public PurchaseRequestRepository(AppDbContext context) : base(context)
    {
    }

    public override Task<PurchaseRequest?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        // Aggregate is loaded with its items. / Aggregate kalemleriyle birlikte yüklenir.
        return Context.PurchaseRequests
            .Include(r => r.Items)
            .FirstOrDefaultAsync(r => r.Id == id, cancellationToken);
    }

    public async Task<IReadOnlyList<PurchaseRequest>> GetByRequesterAsync(string userId, CancellationToken cancellationToken = default)
    {
        return await Context.PurchaseRequests
            .AsNoTracking()
            .Include(r => r.Items)
            .Where(r => r.RequestedBy == userId)
            .OrderByDescending(r => r.CreatedAt)
            .ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<PurchaseRequest>> GetPendingAsync(CancellationToken cancellationToken = default)
    {
        return await Context.PurchaseRequests
            .AsNoTracking()
            .Include(r => r.Items)
            .Where(r => r.Status == PurchaseRequestStatus.Submitted)
            .OrderBy(r => r.SubmittedAt)
            .ToListAsync(cancellationToken);
    }

    public Task<bool> HasOpenReplenishmentAsync(int productId, CancellationToken cancellationToken = default)
    {
        // Open = still moving in the flow. Received and Rejected are finished.
        // Açık = akışta hâlâ ilerliyor. Received ve Rejected bitmiş sayılır.
        return Context.PurchaseRequests.AnyAsync(r =>
            r.Type == RequestType.Replenishment
            && (r.Status == PurchaseRequestStatus.Draft
                || r.Status == PurchaseRequestStatus.Submitted
                || r.Status == PurchaseRequestStatus.Approved
                || r.Status == PurchaseRequestStatus.Ordered)
            && r.Items.Any(i => i.ProductId == productId),
            cancellationToken);
    }
}