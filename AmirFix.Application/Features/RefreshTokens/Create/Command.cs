using MediatR;
namespace AmirFix.Application.Features.RefreshTokens.Create;

public sealed record CreateRefreshTokenCommand(Guid UserId, string Token, DateTime ExpiresAt) : IRequest<Guid>;
