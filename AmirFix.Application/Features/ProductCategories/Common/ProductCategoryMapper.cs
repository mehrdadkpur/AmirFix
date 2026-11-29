using AmirFix.Domain.Entities.Catalog;
namespace AmirFix.Application.Features.ProductCategories.Common;

public static class ProductCategoryMapper
{
    public static ProductCategoryDto ToDto(this ProductCategory category)
    {
        return new ProductCategoryDto(category.Id, category.Name, category.Description, category.IsActive);
    }
}