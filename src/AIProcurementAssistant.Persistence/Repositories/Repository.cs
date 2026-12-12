using AIProcurementAssistant.Application.Abstractions.Persistence;
using AIProcurementAssistant.Domain.Common;
using AIProcurementAssistant.Persistence.Context;
using Microsoft.EntityFrameworkCore;

namespace AIProcurementAssistant.Persistence.Repositories;

/// <summary>
/// Base EF Core repository. Never saves; IUnitOfWork does.
/// Temel EF Core repository'si. Kaydetmez; kaydetme IUnitOfWork'ün işidir.
/// </summary>
public abstract class Repository<T> : IRepository<T> where T : BaseEntity
{
    protected readonly AppDbContext Context;

    protected Repository(AppDbContext context)
    {
        Context = context;
    }

    public virtual Task<T?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        return Context.Set<T>().FirstOrDefaultAsync(e => e.Id == id, cancellationToken);
    }

    public Task<bool> ExistsAsync(int id, CancellationToken cancellationToken = default)
    {
        return Context.Set<T>().AnyAsync(e => e.Id == id, cancellationToken);
    }

    public async Task AddAsync(T entity, CancellationToken cancellationToken = default)
    {
        await Context.Set<T>().AddAsync(entity, cancellationToken);
    }
}