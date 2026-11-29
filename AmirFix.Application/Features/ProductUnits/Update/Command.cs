using AmirFix.Application.Features.ProductUnits.Common;
using MediatR;
namespace AmirFix.Application.Features.ProductUnits.Update;

public sealed record UpdateProductUnitCommand(Guid Id,
    string Name,
    string? Description) : IRequest<ProductUnitDto>;