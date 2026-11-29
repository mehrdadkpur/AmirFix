using AmirFix.Application.Abstractions.Persistence;
using AmirFix.Domain.Entities.Identity;
using MediatR;
namespace AmirFix.Application.Features.LoginHistories.Create;

public sealed class CreateLoginHistoryHandler : IRequestHandler<CreateLoginHistoryCommand, Guid> { private readonly ILoginHistoryRepository _r; private readonly IUnitOfWork _u; public CreateLoginHistoryHandler(ILoginHistoryRepository r, IUnitOfWork u) { _r = r; _u = u; } public async Task<Guid> Handle(CreateLoginHistoryCommand x, CancellationToken ct) { var e = LoginHistory.Create(x.UserId, x.IsSuccessful, x.IpAddress); await _r.AddAsync(e, ct); await _u.SaveChangesAsync(ct); return e.Id; } }
