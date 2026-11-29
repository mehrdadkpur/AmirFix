
using AmirFix.Application.Features.Products.Common;
using MediatR;

namespace AmirFix.Application.Features.Products.GetByName
{
    public sealed record GetProductByNameQuery(string name): IRequest<ProductDto>;
}
