
using AmirFix.Application.Features.ProductUnits.Common;
using MediatR;
namespace AmirFix.Application.Features.ProductUnits.Deactivate;

public sealed record DeactivateProductUnitCommand(Guid Id) : IRequest<ProductUnitDto>;