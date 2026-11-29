using AmirFix.Application.Abstractions.Persistence;
using MediatR;
namespace AmirFix.Application.Features.UserRoles.GetByUser;

public sealed class GetUserRolesHandler : IRequestHandler<GetUserRolesQuery, IReadOnlyList<Guid>>
{ 
    private readonly IUserRoleRepository _repository; 
    public GetUserRolesHandler(IUserRoleRepository repository) => _repository = repository; 
    public async Task<IReadOnlyList<Guid>> Handle(GetUserRolesQuery request, CancellationToken ct)
        => (await _repository.GetAllAsync(ct)).Where(x => x.UserId == request.UserId).Select(x => x.RoleId).ToList(); }