using AmirFix.Domain.Entities.Inventory;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AmirFix.Infrastructure.Persistence.Configurations.Inventory;

public sealed class InventoryCostLayerConfiguration : IEntityTypeConfiguration<InventoryCostLayer>
{
    public void Configure(EntityTypeBuilder<InventoryCostLayer> builder)
    {
        builder.ToTable("InventoryCostLayers", t =>
        {
            t.HasCheckConstraint("CK_InventoryCostLayers_Quantities", "[ReceivedQuantity] > 0 AND [RemainingQuantity] >= 0 AND [RemainingQuantity] <= [ReceivedQuantity]");
            t.HasCheckConstraint("CK_InventoryCostLayers_UnitCost", "[UnitCost] >= 0");
        });
        builder.HasKey(x => x.Id);
        builder.Property(x => x.SourceType).HasMaxLength(40).IsRequired();
        builder.Property(x => x.ReceivedQuantity).HasPrecision(18, 3);
        builder.Property(x => x.RemainingQuantity).HasPrecision(18, 3);
        builder.Property(x => x.UnitCost).HasPrecision(18, 2);
        builder.HasIndex(x => new { x.WarehouseId, x.ProductId, x.CreatedAt, x.Id });
        builder.HasOne<Warehouse>().WithMany().HasForeignKey(x => x.WarehouseId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<AmirFix.Domain.Entities.Catalog.Product>().WithMany().HasForeignKey(x => x.ProductId).OnDelete(DeleteBehavior.Restrict);
    }
}