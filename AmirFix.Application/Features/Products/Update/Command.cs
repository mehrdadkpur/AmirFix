using AmirFix.Application.Features.Products.Common;
using MediatR;
namespace AmirFix.Application.Features.Products.Update;

public sealed record UpdateProductCommand(
    Guid Id, 
    Guid ProductCategoryId, 
    Guid? ProductBrandId,
    Guid ProductUnitId, 
    string Name, 
    string Code, 
    string? Barcode, 
    decimal PurchasePrice, 
    decimal SalePrice, 
    string? Description) : IRequest<ProductDto>;
