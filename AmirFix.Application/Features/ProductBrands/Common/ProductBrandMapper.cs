using AmirFix.Domain.Entities.Catalog;
namespace AmirFix.Application.Features.ProductBrands.Common;

public static class ProductUnitMapper
{
    public static ProductUnitDto ToDto(this ProductBrand brand)
    {
        return new ProductUnitDto(brand.Id, brand.Name, brand.Description, brand.IsActive);
    }
}