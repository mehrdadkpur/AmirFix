using AmirFix.Application.Features.Products.Common;
using MediatR;

namespace AmirFix.Application.Features.Products.Deactivate
{
    public sealed record DeactivateProductCommand(Guid Id) : IRequest<ProductDto>;
}
