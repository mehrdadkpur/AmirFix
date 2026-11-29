using AmirFix.Application.Features.ProductBrands.Common;
using MediatR;
namespace AmirFix.Application.Features.ProductBrands.Update;

public sealed record UpdateProductBrandCommand(Guid Id,
    string Name,
    string? Description) : IRequest<ProductUnitDto>;