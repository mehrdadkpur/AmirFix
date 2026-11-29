using MediatR;
using AmirFix.Application.Features.ProductBrands.Common;
namespace AmirFix.Application.Features.ProductBrands.GetById;

public sealed record GetProductBrandByIdQuery(Guid Id) : IRequest<ProductUnitDto?>;