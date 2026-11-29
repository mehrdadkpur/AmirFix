using AmirFix.Application.Abstractions.Persistence;
using AmirFix.Application.Features.Services.Common;
using MediatR;
namespace AmirFix.Application.Features.Services.GetAll;

public sealed class GetAllServicesHandler : IRequestHandler<GetAllServicesQuery, IReadOnlyList<ServiceDto>>
{
    private readonly IServiceRepository _repository;
    public GetAllServicesHandler(IServiceRepository repository)
    {
        _repository = repository;
    }
    public async Task<IReadOnlyList<ServiceDto>> Handle(GetAllServicesQuery request, CancellationToken cancellationToken)
    {
        var services = await _repository.GetAllAsync(cancellationToken);

        return services.Select(x => x.ToDto()).ToList();
    }
}