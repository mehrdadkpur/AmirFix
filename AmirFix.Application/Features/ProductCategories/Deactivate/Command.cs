using AmirFix.Application.Features.ProductCategories.Common;
using MediatR;
namespace AmirFix.Application.Features.ProductCategories.Deactivate;

public sealed record DeactivateProductCategoryCommand(Guid Id) : IRequest<ProductCategoryDto>;