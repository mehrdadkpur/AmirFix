using AmirFix.Domain.Entities.Inventory;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AmirFix.Infrastructure.Persistence.Configurations.Inventory;

public sealed class InventoryCostConsumptionConfiguration : IEntityTypeConfiguration<InventoryCostConsumption>
{
    public void Configure(EntityTypeBuilder<InventoryCostConsumption> builder)
    {
        builder.ToTable("InventoryCostConsumptions", t =>
        {
            t.HasCheckConstraint("CK_InventoryCostConsumptions_Quantity", "[Quantity] > 0");
            t.HasCheckConstraint("CK_InventoryCostConsumptions_Cost", "[UnitCost] >= 0 AND [TotalCost] >= 0");
        });
        builder.HasKey(x => x.Id);
        builder.Property(x => x.ConsumerType).HasMaxLength(50).IsRequired();
        builder.Property(x => x.Quantity).HasPrecision(18, 3);
        builder.Property(x => x.UnitCost).HasPrecision(18, 2);
        builder.Property(x => x.TotalCost).HasPrecision(18, 2);
        builder.HasIndex(x => new { x.ConsumerType, x.ConsumerId });
        builder.HasOne<InventoryCostLayer>().WithMany().HasForeignKey(x => x.CostLayerId).OnDelete(DeleteBehavior.Restrict);
    }
}