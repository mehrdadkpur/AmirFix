using MediatR;
namespace AmirFix.Application.Features.Roles.Create;

public sealed record CreateRoleCommand(
    string Name,
    string? Description) : IRequest<Guid>;