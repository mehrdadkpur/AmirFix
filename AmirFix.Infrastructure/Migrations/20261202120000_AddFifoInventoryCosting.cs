using AmirFix.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AmirFix.Infrastructure.Migrations;

[DbContext(typeof(AmirFixDbContext))]
[Migration("20261202120000_AddFifoInventoryCosting")]
public sealed class AddFifoInventoryCosting : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "InventoryCostLayers",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                WarehouseId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                ProductId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                SourceType = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: false),
                SourceId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                ReceivedQuantity = table.Column<decimal>(type: "decimal(18,3)", precision: 18, scale: 3, nullable: false),
                RemainingQuantity = table.Column<decimal>(type: "decimal(18,3)", precision: 18, scale: 3, nullable: false),
                UnitCost = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_InventoryCostLayers", x => x.Id);
                table.CheckConstraint("CK_InventoryCostLayers_Quantities", "[ReceivedQuantity] > 0 AND [RemainingQuantity] >= 0 AND [RemainingQuantity] <= [ReceivedQuantity]");
                table.CheckConstraint("CK_InventoryCostLayers_UnitCost", "[UnitCost] >= 0");
                table.ForeignKey("FK_InventoryCostLayers_Products_ProductId", x => x.ProductId, "Products", "Id", onDelete: ReferentialAction.Restrict);
                table.ForeignKey("FK_InventoryCostLayers_Warehouses_WarehouseId", x => x.WarehouseId, "Warehouses", "Id", onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "InventoryCostConsumptions",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                CostLayerId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                ConsumerType = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                ConsumerId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                Quantity = table.Column<decimal>(type: "decimal(18,3)", precision: 18, scale: 3, nullable: false),
                UnitCost = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                TotalCost = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_InventoryCostConsumptions", x => x.Id);
                table.CheckConstraint("CK_InventoryCostConsumptions_Quantity", "[Quantity] > 0");
                table.CheckConstraint("CK_InventoryCostConsumptions_Cost", "[UnitCost] >= 0 AND [TotalCost] >= 0");
                table.ForeignKey("FK_InventoryCostConsumptions_InventoryCostLayers_CostLayerId", x => x.CostLayerId, "InventoryCostLayers", "Id", onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateIndex("IX_InventoryCostLayers_ProductId", "InventoryCostLayers", "ProductId");
        migrationBuilder.CreateIndex("IX_InventoryCostLayers_WarehouseId", "InventoryCostLayers", "WarehouseId");
        migrationBuilder.CreateIndex("IX_InventoryCostLayers_WarehouseId_ProductId_CreatedAt_Id", "InventoryCostLayers", new[] { "WarehouseId", "ProductId", "CreatedAt", "Id" });
        migrationBuilder.CreateIndex("IX_InventoryCostConsumptions_CostLayerId", "InventoryCostConsumptions", "CostLayerId");
        migrationBuilder.CreateIndex("IX_InventoryCostConsumptions_ConsumerType_ConsumerId", "InventoryCostConsumptions", new[] { "ConsumerType", "ConsumerId" });

        migrationBuilder.Sql("""
            INSERT INTO [InventoryCostLayers]
                ([Id], [WarehouseId], [ProductId], [SourceType], [SourceId],
                 [ReceivedQuantity], [RemainingQuantity], [UnitCost], [CreatedAt], [UpdatedAt])
            SELECT NEWID(), s.[WarehouseId], s.[ProductId], N'Opening', NULL,
                   s.[Quantity], s.[Quantity], p.[PurchasePrice], SYSUTCDATETIME(), NULL
            FROM [Stocks] AS s
            INNER JOIN [Products] AS p ON p.[Id] = s.[ProductId]
            WHERE s.[Quantity] > 0;
            """);
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(name: "InventoryCostConsumptions");
        migrationBuilder.DropTable(name: "InventoryCostLayers");
    }
}
