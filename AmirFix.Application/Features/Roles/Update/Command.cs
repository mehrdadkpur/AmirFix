using MediatR;
namespace AmirFix.Application.Features.Roles.Update;

public sealed record UpdateRoleCommand(Guid Id,
    string Name,
    string? Description) : IRequest;
