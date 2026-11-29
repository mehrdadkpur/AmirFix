using AmirFix.Application.Abstractions.Persistence;
using MediatR;
namespace AmirFix.Application.Features.UserRoles.Remove;

public sealed class RemoveUserRoleHandler : IRequestHandler<RemoveUserRoleCommand>
{
    private readonly IUserRoleRepository _repository; private readonly IUnitOfWork _unitOfWork;
    public RemoveUserRoleHandler(IUserRoleRepository repository, IUnitOfWork unitOfWork) { _repository = repository; _unitOfWork = unitOfWork; }
    public async Task Handle(RemoveUserRoleCommand request, CancellationToken ct) { var e = await _repository.GetByIdAsync(request.Id, ct) ?? throw new KeyNotFoundException("User role not found."); _repository.Remove(e); await _unitOfWork.SaveChangesAsync(ct); }
}