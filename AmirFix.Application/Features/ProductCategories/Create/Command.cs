using AmirFix.Application.Features.ProductCategories.Common;
using MediatR;
namespace AmirFix.Application.Features.ProductCategories.Create;

public sealed record CreateProductCategoryCommand(string Name,string? Description) : IRequest<ProductCategoryDto>;