using AmirFix.Application.Abstractions.Persistence;
using MediatR;
namespace AmirFix.Application.Features.RefreshTokens.GetByToken;

public sealed class GetRefreshTokenByTokenHandler : IRequestHandler<GetRefreshTokenByTokenQuery, Guid?>
{
    private readonly IRefreshTokenRepository _repository;
    public GetRefreshTokenByTokenHandler(IRefreshTokenRepository repository) => _repository = repository;
    public async Task<Guid?> Handle(GetRefreshTokenByTokenQuery request, CancellationToken ct)
        => (await _repository.GetAllAsync(ct)).FirstOrDefault(x => x.Token == request.Token)?.Id;
}