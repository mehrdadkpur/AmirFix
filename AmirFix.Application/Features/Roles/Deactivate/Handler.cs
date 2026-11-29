using AmirFix.Application.Abstractions.Persistence;
using MediatR;
namespace AmirFix.Application.Features.Roles.Deactivate;

public sealed class DeactivateRoleHandler : IRequestHandler<DeactivateRoleCommand>
{
    private readonly IRoleRepository _repository; private readonly IUnitOfWork _unitOfWork;
    public DeactivateRoleHandler(IRoleRepository repository, IUnitOfWork unitOfWork) { _repository = repository; _unitOfWork = unitOfWork; }
    public async Task Handle(DeactivateRoleCommand request, CancellationToken ct)
    { var entity = await _repository.GetByIdAsync(request.Id, ct) ?? throw new KeyNotFoundException("Role not found."); entity.Deactivate(); _repository.Update(entity); await _unitOfWork.SaveChangesAsync(ct); }
}