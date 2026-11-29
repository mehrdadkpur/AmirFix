using AmirFix.Domain.Entities.Catalog;
namespace AmirFix.Application.Features.ProductUnits.Common;

public static class ProductUnitMapper
{
    public static ProductUnitDto ToDto(this ProductUnit brand)
    {
        return new ProductUnitDto(brand.Id, brand.Name, brand.Description, brand.IsActive);
    }
}