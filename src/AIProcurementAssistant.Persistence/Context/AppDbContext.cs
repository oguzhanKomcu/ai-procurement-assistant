using AIProcurementAssistant.Application.Abstractions.Persistence;
using AIProcurementAssistant.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using System.Reflection.Emit;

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

    
}