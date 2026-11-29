using AmirFix.Application.Abstractions.Persistence;
using AmirFix.Domain.Entities.Identity;
using MediatR;
namespace AmirFix.Application.Features.RolePermissions.Assign;

public sealed class AssignRolePermissionHandler : IRequestHandler<AssignRolePermissionCommand, Guid>
{
    private readonly IRolePermissionRepository _repository; 
    private readonly IRoleRepository _roles; 
    private readonly IPermissionRepository _permissions; 
    private readonly IUnitOfWork _uow;
    public AssignRolePermissionHandler(IRolePermissionRepository repository, IRoleRepository roles, IPermissionRepository permissions, IUnitOfWork uow) 
    { 
        _repository = repository; 
        _roles = roles; 
        _permissions = permissions; 
        _uow = uow; }
    public async Task<Guid> Handle(AssignRolePermissionCommand r, CancellationToken ct) 
    { 
        if (await _roles.GetByIdAsync(r.RoleId, ct) is null) throw new KeyNotFoundException("Role not found."); 
        if (await _permissions.GetByIdAsync(r.PermissionId, ct) is null) throw new KeyNotFoundException("Permission not found."); 
        if ((await _repository.GetAllAsync(ct)).Any(x => x.RoleId == r.RoleId && x.PermissionId == r.PermissionId)) throw new InvalidOperationException("Permission is already assigned to this role."); 
        var e = RolePermission.Create(r.RoleId, r.PermissionId); 
        await _repository.AddAsync(e, ct); 
        await _uow.SaveChangesAsync(ct); 
        return e.Id; 
    }
}
