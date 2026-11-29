using AmirFix.Application.Features.Products.Common;
using MediatR;
namespace AmirFix.Application.Features.Products.Create;

public sealed record CreateProductCommand(
    Guid ProductCategoryId, 
    Guid? ProductBrandId, 
    Guid ProductUnitId, 
    string Name, 
    string Code, 
    string? Barcode, 
    decimal PurchasePrice, 
    decimal SalePrice, 
    string? Description) : IRequest<ProductDto>;
