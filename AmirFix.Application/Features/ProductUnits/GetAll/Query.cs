using MediatR;
using AmirFix.Application.Features.ProductUnits.Common;
namespace AmirFix.Application.Features.ProductUnits.GetAll;

public sealed record GetAllProductUnitsQuery() : IRequest<IReadOnlyList<ProductUnitDto>>;
