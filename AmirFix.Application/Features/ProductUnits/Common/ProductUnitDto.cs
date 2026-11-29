
namespace AmirFix.Application.Features.ProductUnits.Common;

public sealed record ProductUnitDto(Guid Id, string Name, string? Description , bool IsActive);