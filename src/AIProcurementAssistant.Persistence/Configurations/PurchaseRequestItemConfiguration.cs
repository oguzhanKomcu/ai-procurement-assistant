using AIProcurementAssistant.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AIProcurementAssistant.Persistence.Configurations;

public class PurchaseRequestItemConfiguration : IEntityTypeConfiguration<PurchaseRequestItem>
{
    public void Configure(EntityTypeBuilder<PurchaseRequestItem> builder)
    {
        builder.ToTable("PurchaseRequestItems");

        builder.HasQueryFilter(x => !x.IsDeleted);

        builder.Property(p => p.UnitPrice)
               .HasPrecision(18, 2);

        builder.Ignore(i => i.LineTotal);

        builder.Property(i => i.OrderedUnitPrice)
               .HasPrecision(18, 2);

        builder.Ignore(i => i.OrderedLineTotal);

        builder.Property(i => i.ProductName)
       .HasMaxLength(200).IsRequired();

        builder.HasOne(i => i.Product)
               .WithMany()
               .HasForeignKey(i => i.ProductId)
               .OnDelete(DeleteBehavior.Restrict);
    }
}
