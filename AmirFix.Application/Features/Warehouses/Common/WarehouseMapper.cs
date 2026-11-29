using AmirFix.Domain.Entities.Inventory;
namespace AmirFix.Application.Features.Warehouses.Common;

public static class WarehouseMapper
{
    public static WarehouseDto ToDto(this Warehouse warehouse) 
    {
        return new WarehouseDto(warehouse.Id, warehouse.Name, warehouse.IsActive); 
    }
}