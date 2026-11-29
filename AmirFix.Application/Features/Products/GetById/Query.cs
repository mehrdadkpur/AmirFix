
using AmirFix.Application.Features.Products.Common;
using MediatR;

namespace AmirFix.Application.Features.Products.GetById
{
    public sealed record GetProductByIdQuery(Guid Id): IRequest<ProductDto>;
}
