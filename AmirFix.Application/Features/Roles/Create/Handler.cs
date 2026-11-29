using AmirFix.Application.Abstractions.Persistence;
using AmirFix.Domain.Entities.Identity;
using MediatR;
namespace AmirFix.Application.Features.Roles.Create;

public sealed class CreateRoleHandler : IRequestHandler<CreateRoleCommand, Guid>
{
    private readonly IRoleRepository _repository; private readonly IUnitOfWork _unitOfWork;
    public CreateRoleHandler(IRoleRepository repository, IUnitOfWork unitOfWork) { _repository = repository; _unitOfWork = unitOfWork; }
    public async Task<Guid> Handle(CreateRoleCommand request, CancellationToken ct)
    {
        var entity = Role.Create(request.Name, request.Description); await _repository.AddAsync(entity, ct); await _unitOfWork.SaveChangesAsync(ct); return entity.Id;
    }
}