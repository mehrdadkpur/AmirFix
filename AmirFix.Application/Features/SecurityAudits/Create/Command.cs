using MediatR;
namespace AmirFix.Application.Features.SecurityAudits.Create;

public sealed record CreateSecurityAuditCommand(Guid? UserId, string Action, string EntityName, string? EntityId, string? Details) : IRequest<Guid>;
