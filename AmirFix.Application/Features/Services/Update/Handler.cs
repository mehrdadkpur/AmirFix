using AmirFix.Application.Abstractions.Persistence;
using AmirFix.Application.Common.Exceptions;
using AmirFix.Application.Features.Services.Common;
using MediatR;
namespace AmirFix.Application.Features.Services.Update;

public sealed class UpdateServiceHandler : IRequestHandler<UpdateServiceCommand , ServiceDto>
{
    private readonly IServiceRepository _repository; 
    private readonly IUnitOfWork _unitOfWork;
    public UpdateServiceHandler(IServiceRepository repository, IUnitOfWork unitOfWork) 
    { 
        _repository = repository; 
        _unitOfWork = unitOfWork;
    }
    public async Task<ServiceDto> Handle(UpdateServiceCommand request, CancellationToken cancellationToken)
    {
        var service = await _repository.GetByIdAsync(request.Id, cancellationToken);

        if (service == null)
        {
            throw new ServiceNotFoundException(request.Id);
        }
        
        service.Update(request.Name, request.Description);
        
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return service.ToDto();
    }
}