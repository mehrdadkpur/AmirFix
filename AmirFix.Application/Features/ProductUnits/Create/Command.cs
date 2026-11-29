using AmirFix.Application.Features.ProductUnits.Common;
using MediatR;
namespace AmirFix.Application.Features.ProductUnits.Create;

public sealed record CreateProductUnitCommand(
    string Name,
    string? Description) : IRequest<ProductUnitDto>;