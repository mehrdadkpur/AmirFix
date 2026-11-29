namespace AmirFix.Application.Features.ProductCategories.Common;

public sealed record ProductCategoryDto(Guid Id, string Name, string? Description, bool IsActive);