using AIProcurementAssistant.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AIProcurementAssistant.Persistence.Configurations;

/// <summary>
/// Table rules for Product.
/// Product için tablo kuralları.
/// </summary>
public class ProductConfiguration : IEntityTypeConfiguration<Product>
{
    /// <summary>
    /// Configures columns, indexes and relations.
    /// Sütunları, index'leri ve ilişkileri ayarlar.
    /// </summary>
    public void Configure(EntityTypeBuilder<Product> builder)
    {
        builder.ToTable("Products");
        builder.HasQueryFilter(x => !x.IsDeleted);
        // Columns / Sütunlar
        builder.Property(p => p.Name)
            .IsRequired()
            .HasMaxLength(200);

        builder.Property(p => p.Sku)
            .IsRequired()
            .HasMaxLength(50);

        builder.Property(p => p.UnitPrice)
            .HasPrecision(18, 2);

        // Unique among non-deleted products. / Silinmemiş ürünler arasında benzersiz.
        builder.HasIndex(p => p.Sku)
            .IsUnique()
            .HasFilter("[IsDeleted] = 0");

        // Calculated, not stored. / Hesaplanır, saklanmaz.
        builder.Ignore(p => p.IsCritical);

        // Product -> Category: another aggregate, so Restrict.
        // Product -> Category: başka bir aggregate, bu yüzden Restrict.
        builder.HasOne(p => p.Category)
            .WithMany()
            .HasForeignKey(p => p.CategoryId)
            .OnDelete(DeleteBehavior.Restrict);

        // Product -> Movements: part of the aggregate, so Cascade.
        // Product -> Movements: aggregate'in parçası, bu yüzden Cascade.
        builder.HasMany(p => p.Movements)
            .WithOne()
            .HasForeignKey(m => m.ProductId)
            .OnDelete(DeleteBehavior.Cascade);

        // Read/write the list through the _movements field.
        // Listeyi _movements alanı üzerinden oku/yaz.
        builder.Navigation(p => p.Movements)
            .UsePropertyAccessMode(PropertyAccessMode.Field);
    }
}