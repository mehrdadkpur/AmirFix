using MediatR;
using AmirFix.Application.Features.ProductCategories.Common;
namespace AmirFix.Application.Features.ProductCategories.GetAll;

public sealed record GetAllProductCategoriesQuery() : IRequest<IReadOnlyList<ProductCategoryDto>>;