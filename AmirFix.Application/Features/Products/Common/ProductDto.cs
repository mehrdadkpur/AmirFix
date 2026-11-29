namespace AmirFix.Application.Features.Products.Common;

public sealed record ProductDto(
    Guid Id, 
    Guid ProductCategoryId, 
    Guid? ProductBrandId, 
    Guid ProductUnitId, 
    string Name, 
    string Code, 
    string? Barcode, 
    decimal PurchasePrice, 
    decimal SalePrice, 
    string? Description, 
    bool IsActive);
