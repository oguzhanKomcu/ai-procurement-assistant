using AIProcurementAssistant.Application.Abstractions.Persistence;
using AIProcurementAssistant.Domain.Entities;
using AIProcurementAssistant.Persistence.Context;
using Microsoft.EntityFrameworkCore;

namespace AIProcurementAssistant.Persistence.Repositories;

public class SupplierRepository : Repository<Supplier>, ISupplierRepository
{
    public SupplierRepository(AppDbContext context) : base(context)
    {
    }

    public override Task<Supplier?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        // Catalog is loaded too; prices are needed when ordering. / Katalog da yüklenir; sipariş verirken fiyatlar lazım.
        return Context.Suppliers
            .Include(s => s.Products)
            .FirstOrDefaultAsync(s => s.Id == id, cancellationToken);
    }
}