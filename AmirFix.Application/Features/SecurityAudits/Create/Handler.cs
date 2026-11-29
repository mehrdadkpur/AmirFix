using AmirFix.Application.Abstractions.Persistence;
using AmirFix.Domain.Entities.Identity;
using MediatR;
namespace AmirFix.Application.Features.SecurityAudits.Create;

public sealed class CreateSecurityAuditHandler : IRequestHandler<CreateSecurityAuditCommand, Guid> { private readonly ISecurityAuditRepository _r; private readonly IUnitOfWork _u; public CreateSecurityAuditHandler(ISecurityAuditRepository r, IUnitOfWork u) { _r = r; _u = u; } public async Task<Guid> Handle(CreateSecurityAuditCommand x, CancellationToken ct) { var e = SecurityAudit.Create(x.UserId, x.Action, x.EntityName, x.EntityId, x.Details); await _r.AddAsync(e, ct); await _u.SaveChangesAsync(ct); return e.Id; } }
