using AIProcurementAssistant.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AIProcurementAssistant.Persistence.Configurations;

public class PurchaseRequestConfiguration : IEntityTypeConfiguration<PurchaseRequest>
{
    public void Configure(EntityTypeBuilder<PurchaseRequest> builder)
    {
        builder.ToTable("PurchaseRequests");

        builder.HasQueryFilter(x => !x.IsDeleted);

        builder.Property(r => r.Title)
            .IsRequired()
            .HasMaxLength(200);

        builder.Property(r => r.Justification)
            .IsRequired()
            .HasMaxLength(2000);

        builder.Property(r => r.RequestedBy)
            .IsRequired()
            .HasMaxLength(450);

        builder.Property(r => r.DecidedBy)
            .HasMaxLength(450);

        builder.Property(r => r.RejectionReason)
            .HasMaxLength(1000);

        builder.HasIndex(r => r.Type);

        builder.Property(r => r.OrderedBy)
            .HasMaxLength(450);

        builder.Property(r => r.ReceivedBy)
            .HasMaxLength(450);

        builder.Property(r => r.FulfilledBy)
            .HasMaxLength(450);

        builder.Ignore(r => r.OrderedTotalAmount);

        builder.Ignore(r => r.TotalAmount);

        builder.HasIndex(r => r.RequestedBy);

        builder.HasIndex(r => r.Status);

        builder.HasOne(r => r.Supplier)
            .WithMany()
            .HasForeignKey(r => r.SupplierId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasMany(r => r.Items)
            .WithOne()
            .HasForeignKey(i => i.PurchaseRequestId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.Navigation(r => r.Items)
            .UsePropertyAccessMode(PropertyAccessMode.Field);

        builder.Property<byte[]>("RowVersion")
               .IsRowVersion();
    }
}