using AmirFix.Domain.Entities.Catalog;

namespace AmirFix.Application.Features.Products.Common;

public static class ProductMapper
{
    public static ProductDto ToDto(this Product product) 
    { 
        return new ProductDto (
            product.Id, 
            product.ProductCategoryId, 
            product.ProductBrandId, 
            product.ProductUnitId, 
            product.Name, 
            product.Code, 
            product.Barcode, 
            product.PurchasePrice, 
            product.SalePrice, 
            product.Description, 
            product.IsActive); 
    }
}