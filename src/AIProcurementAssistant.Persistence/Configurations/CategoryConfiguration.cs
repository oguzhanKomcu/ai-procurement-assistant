using AIProcurementAssistant.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace AIProcurementAssistant.Persistence.Configurations;

public class CategoryConfiguration : IEntityTypeConfiguration<Category>
{
    public void Configure(EntityTypeBuilder<Category> builder)
    {
        builder.ToTable("Categories");

        builder.HasQueryFilter(x => !x.IsDeleted);

        builder.Property(c => c.Name)
            .IsRequired()
            .HasMaxLength(100);

        // Unique among non-deleted categories. / Silinmemiş kategoriler arasında benzersiz.
        builder.HasIndex(c => c.Name)
            .IsUnique()
            .HasFilter("[IsDeleted] = 0");

        builder.Property(c => c.Description)
            .HasMaxLength(500);
    }
}
