using AmirFix.Application.Abstractions.Persistence;
using AmirFix.Application.Common.Exceptions;
using AmirFix.Application.Features.Services.Common;
using MediatR;
namespace AmirFix.Application.Features.Services.Deactivate;

public sealed class DeactivateServiceHandler : IRequestHandler<DeactivateServiceCommand, ServiceDto>
{
    private readonly IServiceRepository _repository;
    private readonly IUnitOfWork _unitOfWork;
    public DeactivateServiceHandler(IServiceRepository repository, IUnitOfWork unitOfWork)
    {
        _repository = repository; _unitOfWork = unitOfWork;
    }
    public async Task<ServiceDto> Handle(DeactivateServiceCommand request, CancellationToken cancellationToken)
    {
        var service = await _repository.GetByIdAsync(request.Id, cancellationToken);

        if (service == null)
        {
            throw new ServiceNotFoundException(request.Id);
        }

        service.Deactivate();

        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return service.ToDto();
    }
}