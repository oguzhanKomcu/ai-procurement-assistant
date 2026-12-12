using AIProcurementAssistant.Application.Abstractions.Persistence;
using AIProcurementAssistant.Domain.Entities;
using AIProcurementAssistant.Persistence.Context;
using Microsoft.EntityFrameworkCore;

namespace AIProcurementAssistant.Persistence.Repositories;

public class ProductRepository : Repository<Product>, IProductRepository
{
    public ProductRepository(AppDbContext context) : base(context)
    {
    }

    public override Task<Product?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        return Context.Products
            .Include(p => p.Category)
            .FirstOrDefaultAsync(p => p.Id == id, cancellationToken);
    }

    public async Task<IReadOnlyList<Product>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        return await Context.Products
            .AsNoTracking()
            .Include(p => p.Category)
            .OrderBy(p => p.Name)
            .ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<Product>> GetCriticalAsync(CancellationToken cancellationToken = default)
    {
        // IsCritical is not a column, so the formula is written here. / IsCritical sütun değil, formül burada yazılır.
        return await Context.Products
            .AsNoTracking()
            .Include(p => p.Category)
            .Where(p => p.CurrentStock <= p.MinimumStock)
            .OrderBy(p => p.Name)
            .ToListAsync(cancellationToken);
    }

    public Task<bool> SkuExistsAsync(string sku, CancellationToken cancellationToken = default)
    {
        return Context.Products.AnyAsync(p => p.Sku == sku, cancellationToken);
    }

    public Task<bool> AnyInCategoryAsync(int categoryId, CancellationToken cancellationToken = default)
    {
        return Context.Products.AnyAsync(p => p.CategoryId == categoryId, cancellationToken);
    }
}