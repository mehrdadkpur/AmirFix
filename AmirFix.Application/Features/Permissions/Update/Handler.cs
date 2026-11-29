using AmirFix.Application.Abstractions.Persistence;
using MediatR;
namespace AmirFix.Application.Features.Permissions.Update;

public sealed class UpdatePermissionHandler : IRequestHandler<UpdatePermissionCommand>
{
    private readonly IPermissionRepository _repository; private readonly IUnitOfWork _unitOfWork;
    public UpdatePermissionHandler(IPermissionRepository repository, IUnitOfWork unitOfWork) { _repository = repository; _unitOfWork = unitOfWork; }
    public async Task Handle(UpdatePermissionCommand request, CancellationToken ct)
    { var entity = await _repository.GetByIdAsync(request.Id, ct) ?? throw new KeyNotFoundException("Permission not found."); entity.Update(request.Module, request.Name, request.Description); _repository.Update(entity); await _unitOfWork.SaveChangesAsync(ct); }
}