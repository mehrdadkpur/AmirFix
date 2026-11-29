namespace AmirFix.Application.Features.Permissions.Common;

public sealed record PermissionDto(
    Guid Id, 
    string Module, 
    string Name ,
    string? Description);