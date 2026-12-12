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
}