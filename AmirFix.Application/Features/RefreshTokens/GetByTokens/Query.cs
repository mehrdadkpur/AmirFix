using MediatR;
namespace AmirFix.Application.Features.RefreshTokens.GetByToken;

public sealed record GetRefreshTokenByTokenQuery(string Token) : IRequest<Guid?>;
