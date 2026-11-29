using AmirFix.Application.Abstractions.Persistence;
using MediatR;
namespace AmirFix.Application.Features.Roles.Update;

public sealed class UpdateRoleHandler : IRequestHandler<UpdateRoleCommand>
{
    private readonly IRoleRepository _repository; private readonly IUnitOfWork _unitOfWork;
    public UpdateRoleHandler(IRoleRepository repository, IUnitOfWork unitOfWork) { _repository = repository; _unitOfWork = unitOfWork; }
    public async Task Handle(UpdateRoleCommand request, CancellationToken ct)
    { var entity = await _repository.GetByIdAsync(request.Id, ct) ?? throw new KeyNotFoundException("Role not found."); entity.Update(request.Name, request.Description); _repository.Update(entity); await _unitOfWork.SaveChangesAsync(ct); }
}