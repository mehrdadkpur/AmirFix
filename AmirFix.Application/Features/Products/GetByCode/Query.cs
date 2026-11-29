
using AmirFix.Application.Features.Products.Common;
using MediatR;

namespace AmirFix.Application.Features.Products.GetByCode
{
    public sealed record GetProductByCodeQuery(string code): IRequest<ProductDto>;
}
