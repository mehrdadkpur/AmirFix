using AmirFix.Application.Features.ProductBrands.Common;
using MediatR;
namespace AmirFix.Application.Features.ProductBrands.Create;

public sealed record CreateProductBrandCommand(
    string Name,
    string? Description) : IRequest<ProductUnitDto>;