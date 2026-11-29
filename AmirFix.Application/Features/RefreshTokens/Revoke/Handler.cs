using AmirFix.Application.Abstractions.Persistence;
using MediatR;
namespace AmirFix.Application.Features.RefreshTokens.Revoke;

public sealed class RevokeRefreshTokenHandler : IRequestHandler<RevokeRefreshTokenCommand> { private readonly IRefreshTokenRepository _r; private readonly IUnitOfWork _u; public RevokeRefreshTokenHandler(IRefreshTokenRepository r, IUnitOfWork u) { _r = r; _u = u; } public async Task Handle(RevokeRefreshTokenCommand x, CancellationToken ct) { var e = await _r.GetByIdAsync(x.Id, ct) ?? throw new KeyNotFoundException("Refresh token not found."); e.Revoke(); _r.Update(e); await _u.SaveChangesAsync(ct); } }
