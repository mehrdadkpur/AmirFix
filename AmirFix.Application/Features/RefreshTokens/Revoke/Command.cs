using MediatR;
namespace AmirFix.Application.Features.RefreshTokens.Revoke;

public sealed record RevokeRefreshTokenCommand(Guid Id) : IRequest;