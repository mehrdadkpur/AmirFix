using AmirFix.Application.Features.ProductBrands.Common;
using MediatR;
namespace AmirFix.Application.Features.ProductBrands.Deactivate;

public sealed record DeactivateProductBrandCommand(Guid Id) : IRequest<ProductUnitDto>;