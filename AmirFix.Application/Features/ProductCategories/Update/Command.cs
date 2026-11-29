using AmirFix.Application.Features.ProductCategories.Common;
using MediatR;
namespace AmirFix.Application.Features.ProductCategories.Update;

public sealed record UpdateProductCategoryCommand(Guid Id, string Name, string? Description) : IRequest<ProductCategoryDto>;