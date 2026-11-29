using AmirFix.Application.Abstractions.Persistence;
using AmirFix.Domain.Entities.Identity;
using MediatR;
namespace AmirFix.Application.Features.Permissions.Create;

public sealed class CreatePermissionHandler : IRequestHandler<CreatePermissionCommand, Guid>
{
    private readonly IPermissionRepository _repository; private readonly IUnitOfWork _unitOfWork;
    public CreatePermissionHandler(IPermissionRepository repository, IUnitOfWork unitOfWork) { _repository = repository; _unitOfWork = unitOfWork; }
    public async Task<Guid> Handle(CreatePermissionCommand request, CancellationToken ct)
    {
        var entity = Permission.Create(request.Module, request.Name, request.Description); await _repository.AddAsync(entity, ct); await _unitOfWork.SaveChangesAsync(ct); return entity.Id;
    }
}