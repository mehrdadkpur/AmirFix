using MediatR;
using AmirFix.Application.Features.ProductBrands.Common;
namespace AmirFix.Application.Features.ProductBrands.GetAll;

public sealed record GetAllProductBrandsQuery() : IRequest<IReadOnlyList<ProductUnitDto>>;
