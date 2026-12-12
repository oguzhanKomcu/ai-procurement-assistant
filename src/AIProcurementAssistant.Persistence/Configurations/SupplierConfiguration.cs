using AIProcurementAssistant.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AIProcurementAssistant.Persistence.Configurations;

public class SupplierConfiguration : IEntityTypeConfiguration<Supplier>
{
    public void Configure(EntityTypeBuilder<Supplier> builder)
    {
        builder.ToTable("Suppliers");
        builder.HasQueryFilter(x => !x.IsDeleted);
        // Columns / Sütunlar
        builder.Property(s => s.Name)
            .IsRequired()
            .HasMaxLength(200);

        builder.Property(s => s.TaxNumber)
            .IsRequired()
            .HasMaxLength(20);

        builder.Property(s => s.Email)
            .IsRequired()
            .HasMaxLength(256);

        builder.Property(s => s.Phone)
            .HasMaxLength(30);


        builder.HasIndex(s => s.TaxNumber)
            .IsUnique()
            .HasFilter("[IsDeleted] = 0");

        builder.HasMany(s => s.Products)
            .WithOne(sp => sp.Supplier)
            .HasForeignKey(sp => sp.SupplierId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.Navigation(s => s.Products)
            .UsePropertyAccessMode(PropertyAccessMode.Field);
    }
}