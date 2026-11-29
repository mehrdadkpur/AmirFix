
using AmirFix.Application.Features.ProductBrands.Common;
using MediatR;
namespace AmirFix.Application.Features.ProductBrands.Activate;

public sealed record ActivateProductBrandCommand(Guid Id) : IRequest<ProductUnitDto>;