
using MediatR;
namespace AmirFix.Application.Features.Roles.Deactivate;

public sealed record DeactivateRoleCommand(Guid Id) : IRequest;