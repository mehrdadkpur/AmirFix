using MediatR;
using AmirFix.Application.Features.ProductCategories.Common;
namespace AmirFix.Application.Features.ProductCategories.GetById;

public sealed record GetProductCategoryByIdQuery(Guid Id) : IRequest<ProductCategoryDto>;