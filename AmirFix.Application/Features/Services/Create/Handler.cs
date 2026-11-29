using AmirFix.Application.Abstractions.Persistence;
using AmirFix.Application.Common.Exceptions;
using AmirFix.Application.Features.Services.Common;
using AmirFix.Domain.Entities.Catalog;
using MediatR;
namespace AmirFix.Application.Features.Services.Create;

public sealed class CreateServiceHandler : IRequestHandler<CreateServiceCommand, ServiceDto>
{
    private readonly IServiceRepository _repository; 
    private readonly IUnitOfWork _unitOfWork;
    public CreateServiceHandler(IServiceRepository repository, IUnitOfWork unitOfWork) 
    { 
        _repository = repository; 
        _unitOfWork = unitOfWork;
    }
    public async Task<ServiceDto> Handle(CreateServiceCommand request, CancellationToken cancellationToken)
    {
        var exsitName = await _repository.ExistsServiceNameAsync(request.Name, cancellationToken);

        if (exsitName)
        {
            throw new DuplicateServiceNameException(request.Name);
        }

        var service = Service.Create(request.Name, request.Description);
        
        await _repository.AddAsync(service, cancellationToken);
        
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        
        return service.ToDto();
    }
}