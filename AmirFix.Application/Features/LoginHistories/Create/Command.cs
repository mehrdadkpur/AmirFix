using MediatR;
namespace AmirFix.Application.Features.LoginHistories.Create;

public sealed record CreateLoginHistoryCommand(Guid? UserId, bool IsSuccessful, string? IpAddress) : IRequest<Guid>;
