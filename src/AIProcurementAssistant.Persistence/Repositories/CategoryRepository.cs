using AIProcurementAssistant.Application.Abstractions.Persistence;
using AIProcurementAssistant.Domain.Entities;
using AIProcurementAssistant.Persistence.Context;
using Microsoft.EntityFrameworkCore;

namespace AIProcurementAssistant.Persistence.Repositories;

public class CategoryRepository : Repository<Category>, ICategoryRepository
{
    public CategoryRepository(AppDbContext context) : base(context)
    {
    }

    public async Task<IReadOnlyList<Category>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        return await Context.Categories
            .AsNoTracking()
            .OrderBy(c => c.Name)
            .ToListAsync(cancellationToken);
    }

    public Task<bool> NameExistsAsync(string name, int? excludeId = null, CancellationToken cancellationToken = default)
    {
        return Context.Categories
            .AnyAsync(c => c.Name == name && (excludeId == null || c.Id != excludeId), cancellationToken);
    }
}