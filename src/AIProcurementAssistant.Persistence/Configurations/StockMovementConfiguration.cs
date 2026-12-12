using AIProcurementAssistant.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace AIProcurementAssistant.Persistence.Configurations;

public class StockMovementConfiguration : IEntityTypeConfiguration<StockMovement>
{
    public void Configure(Microsoft.EntityFrameworkCore.Metadata.Builders.EntityTypeBuilder<StockMovement> builder)
    {
        builder.ToTable("StockMovements");

        builder.HasQueryFilter(x => !x.IsDeleted);

        builder.Property(c => c.Description)
               .HasMaxLength(500);

    }



}
