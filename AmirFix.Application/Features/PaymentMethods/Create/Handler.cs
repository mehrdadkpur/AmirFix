using AmirFix.Application.Abstractions.Persistence;
using AmirFix.Domain.Entities.Finance;
using MediatR;
namespace AmirFix.Application.Features.PaymentMethods.Create;

public sealed class CreatePaymentMethodHandler : IRequestHandler<CreatePaymentMethodCommand, Guid>
{
    private readonly IPaymentMethodRepository _repository; private readonly IUnitOfWork _unitOfWork;
    public CreatePaymentMethodHandler(IPaymentMethodRepository repository, IUnitOfWork unitOfWork) { _repository = repository; _unitOfWork = unitOfWork; }
    public async Task<Guid> Handle(CreatePaymentMethodCommand request, CancellationToken ct)
    {
        var entity = PaymentMethod.Create(request.Name, request.Description); await _repository.AddAsync(entity, ct); await _unitOfWork.SaveChangesAsync(ct); return entity.Id;
    }
}