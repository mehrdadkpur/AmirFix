using AmirFix.Application.Abstractions.Persistence;
using AmirFix.Application.Features.Services.Common;
using MediatR;
namespace AmirFix.Application.Features.Services.GetById;

public sealed class GetServiceByIdHandler : IRequestHandler<GetServiceByIdQuery, ServiceDto?>
{
    private readonly IServiceRepository _repository;
    public GetServiceByIdHandler(IServiceRepository repository) 
    { 
        _repository = repository; 
    }
    public async Task<ServiceDto?> Handle(GetServiceByIdQuery request, CancellationToken cancellationToken)
    { 
        var service = await _repository.GetByIdAsync(request.Id, cancellationToken); 

        return service?.ToDto();
    }
}