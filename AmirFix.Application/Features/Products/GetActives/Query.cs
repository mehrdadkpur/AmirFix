using AmirFix.Application.Features.Products.Common;
using MediatR;

namespace AmirFix.Application.Features.Products.GetActives
{
    public sealed record GetActiveProductsQuery(): IRequest<IReadOnlyList< ProductDto>>;
}
