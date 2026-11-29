
using AmirFix.Application.Features.ProductUnits.Common;
using MediatR;
namespace AmirFix.Application.Features.ProductUnits.Activate;

public sealed record ActivateProductUnitCommand(Guid Id) : IRequest<ProductUnitDto>;