using MediatR;
using AmirFix.Application.Features.ProductUnits.Common;

namespace AmirFix.Application.Features.ProductUnits.GetById;

public sealed record GetProductUnitByIdQuery(Guid Id) : IRequest<ProductUnitDto?>;