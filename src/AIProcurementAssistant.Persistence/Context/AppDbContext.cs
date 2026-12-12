using AIProcurementAssistant.Application.Abstractions.Persistence;
using AIProcurementAssistant.Application.Common;
using AIProcurementAssistant.Domain.Common;
using AIProcurementAssistant.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace AIProcurementAssistant.Persistence.Context;

/// <summary>
/// EF Core database context. Also acts as the unit of work.
/// EF Core veritabanı bağlamı. Aynı zamanda unit of work görevi görür.
/// </summary>
public class AppDbContext : DbContext, IUnitOfWork
{
    /// <summary>
    /// Options (connection string, provider) are given by DI.
    /// Ayarlar (bağlantı, sağlayıcı) DI tarafından verilir.
    /// </summary>
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    /// <summary>
    /// Products table.
    /// Ürünler tablosu.
    /// </summary>
    public DbSet<Product> Products => Set<Product>();

    /// <summary>
    /// Categories table.
    /// Kategoriler tablosu.
    /// </summary>
    public DbSet<Category> Categories => Set<Category>();

    /// <summary>
    /// Suppliers table.
    /// Tedarikçiler tablosu.
    /// </summary>
    public DbSet<Supplier> Suppliers => Set<Supplier>();

    /// <summary>
    /// Purchase requests table.
    /// Satın alma talepleri tablosu.
    /// </summary>
    public DbSet<PurchaseRequest> PurchaseRequests => Set<PurchaseRequest>();

    /// <summary>
    /// Applies all entity configurations in this project.
    /// Bu projedeki bütün entity ayarlarını uygular.
    /// </summary>
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Finds every IEntityTypeConfiguration class (Lesson 4.2). / Bütün IEntityTypeConfiguration sınıflarını bulur (Ders 4.2).
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);
    }

    /// <summary>
    /// Sets audit dates, then saves all changes.
    /// Kayıt tarihlerini doldurur, sonra bütün değişiklikleri kaydeder.
    /// </summary>
    public override async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        SetUpdatedAt();

        try
        {
            return await base.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateConcurrencyException ex)
        {
            throw new ConcurrencyException("The record was changed by another user.", ex);
        }
    }

    /// <summary>
    /// Fills UpdatedAt for every modified entity.
    /// Değişen her entity için UpdatedAt alanını doldurur.
    /// </summary>
    private void SetUpdatedAt()
    {
        var now = DateTime.UtcNow;

        foreach (var entry in ChangeTracker.Entries<BaseEntity>())
        {
            if (entry.State == EntityState.Modified)
            {
                entry.Property(e => e.UpdatedAt).CurrentValue = now;
            }
        }
    }

}