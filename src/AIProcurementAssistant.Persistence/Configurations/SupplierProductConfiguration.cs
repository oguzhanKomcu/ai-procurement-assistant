using AIProcurementAssistant.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace AIProcurementAssistant.Persistence.Configurations;

public class SupplierProductConfiguration : IEntityTypeConfiguration<SupplierProduct>
{
    public void Configure(EntityTypeBuilder<SupplierProduct> builder)
    {
        builder.ToTable("SupplierProducts");
        builder.HasQueryFilter(x => !x.IsDeleted);
        builder.Property(p => p.Price)
            .HasPrecision(18, 2);
        builder.HasIndex(sp => new { sp.SupplierId, sp.ProductId }).IsUnique();
        builder.HasOne(p => p.Product)
       .WithMany()
       .HasForeignKey(p => p.ProductId)
       .OnDelete(DeleteBehavior.Restrict);

    }       
}
