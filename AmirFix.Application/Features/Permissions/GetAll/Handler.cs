using AmirFix.Application.Abstractions.Persistence;
using AmirFix.Application.Features.Permissions.Common;
using MediatR;
namespace AmirFix.Application.Features.Permissions.GetAll;

public sealed class GetAllPermissionsHandler : IRequestHandler<GetAllPermissionsQuery, IReadOnlyList<PermissionDto>>
{
    private readonly IPermissionRepository _repository; public GetAllPermissionsHandler(IPermissionRepository repository) => _repository = repository;
    public async Task<IReadOnlyList<PermissionDto>> Handle(GetAllPermissionsQuery request, CancellationToken ct) => (await _repository.GetAllAsync(ct)).Select(x => x.ToResponse()).ToList();
}