using AmirFix.Application.Features.Products.Common;
using MediatR;

namespace AmirFix.Application.Features.Products.Activate
{
    public sealed record ActivateProductCommand(Guid Id) : IRequest<ProductDto>;
}
