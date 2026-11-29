using AmirFix.Application.Features.ProductCategories.Common;
using MediatR;
namespace AmirFix.Application.Features.ProductCategories.Activate;

public sealed record ActivateProductCategoryCommand(Guid Id) : IRequest<ProductCategoryDto>;