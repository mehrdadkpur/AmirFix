using AmirFix.Application.Abstractions.Persistence;
using AmirFix.Domain.Entities.Identity;
using MediatR;
namespace AmirFix.Application.Features.RefreshTokens.Create;

public sealed class CreateRefreshTokenHandler : IRequestHandler<CreateRefreshTokenCommand, Guid>
{
    private readonly IRefreshTokenRepository _repository; private readonly IUnitOfWork _uow;
    public CreateRefreshTokenHandler(IRefreshTokenRepository repository, IUnitOfWork uow) { _repository = repository; _uow = uow; }
    public async Task<Guid> Handle(CreateRefreshTokenCommand request, CancellationToken ct) { var e = RefreshToken.Create(request.UserId, request.Token, request.ExpiresAt); await _repository.AddAsync(e, ct); await _uow.SaveChangesAsync(ct); return e.Id; }
}