using MediatR;
namespace AmirFix.Application.Features.Roles.Activate;

public sealed record ActivateRoleCommand(Guid Id) : IRequest;