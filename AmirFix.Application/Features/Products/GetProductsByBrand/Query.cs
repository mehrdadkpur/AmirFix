using AmirFix.Application.Features.Products.Common;
using MediatR;

namespace AmirFix.Application.Features.Products.GetProductsByBrand
{
    public sealed record GetProductsByBrandQuery(Guid brandId): IRequest<IReadOnlyList< ProductDto>>;
}
