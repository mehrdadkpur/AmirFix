using MediatR;
namespace AmirFix.Application.Features.Permissions.Update;

public sealed record UpdatePermissionCommand(Guid Id,
    string Module,
    string Name,
    string? Description) : IRequest;