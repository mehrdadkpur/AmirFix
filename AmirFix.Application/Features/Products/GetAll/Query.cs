using AmirFix.Application.Features.Products.Common;
using MediatR;

namespace AmirFix.Application.Features.Products.GetAll
{
    public sealed record GetAllProductsQuery(): IRequest<IReadOnlyList< ProductDto>>;
}
