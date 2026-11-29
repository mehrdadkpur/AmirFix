using AmirFix.Application.Abstractions.Persistence;
using MediatR;
namespace AmirFix.Application.Features.Roles.Activate;

public sealed class ActivateRoleHandler : IRequestHandler<ActivateRoleCommand>
{
    private readonly IRoleRepository _repository; private readonly IUnitOfWork _unitOfWork;
    public ActivateRoleHandler(IRoleRepository repository, IUnitOfWork unitOfWork) { _repository = repository; _unitOfWork = unitOfWork; }
    public async Task Handle(ActivateRoleCommand request, CancellationToken ct)
    { var entity = await _repository.GetByIdAsync(request.Id, ct) ?? throw new KeyNotFoundException("Role not found."); entity.Activate(); _repository.Update(entity); await _unitOfWork.SaveChangesAsync(ct); }
}