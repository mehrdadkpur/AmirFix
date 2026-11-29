using AmirFix.Application.Abstractions.Persistence;
using AmirFix.Domain.Entities.Identity;
using MediatR;
namespace AmirFix.Application.Features.UserRoles.Assign;

public sealed class AssignUserRoleHandler : IRequestHandler<AssignUserRoleCommand, Guid>
{
    private readonly IUserRoleRepository _repository;
    private readonly IUserRepository _users;
    private readonly IRoleRepository _roles;
    private readonly IUnitOfWork _unitOfWork;
    public AssignUserRoleHandler(IUserRoleRepository repository, IUserRepository users, IRoleRepository roles, IUnitOfWork unitOfWork) { _repository = repository; _users = users; _roles = roles; _unitOfWork = unitOfWork; }
    public async Task<Guid> Handle(AssignUserRoleCommand request, CancellationToken ct)
    {
        if (await _users.GetByIdAsync(request.UserId, ct) is null) throw new KeyNotFoundException("User not found.");
        if (await _roles.GetByIdAsync(request.RoleId, ct) is null) throw new KeyNotFoundException("Role not found.");
        if ((await _repository.GetAllAsync(ct)).Any(x => x.UserId == request.UserId && x.RoleId == request.RoleId)) throw new InvalidOperationException("Role is already assigned to this user.");
        var entity = UserRole.Create(request.UserId, request.RoleId); await _repository.AddAsync(entity, ct); await _unitOfWork.SaveChangesAsync(ct); return entity.Id;
    }
}
