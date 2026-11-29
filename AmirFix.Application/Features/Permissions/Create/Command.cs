using MediatR;
namespace AmirFix.Application.Features.Permissions.Create;

public sealed record CreatePermissionCommand(
    string Module,
    string Name,
    string? Description) : IRequest<Guid>;