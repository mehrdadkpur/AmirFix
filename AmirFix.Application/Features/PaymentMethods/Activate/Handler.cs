using AmirFix.Application.Abstractions.Persistence;
using MediatR;
namespace AmirFix.Application.Features.PaymentMethods.Activate;

public sealed class ActivatePaymentMethodHandler : IRequestHandler<ActivatePaymentMethodCommand>
{
    private readonly IPaymentMethodRepository _repository; private readonly IUnitOfWork _unitOfWork;
    public ActivatePaymentMethodHandler(IPaymentMethodRepository repository, IUnitOfWork unitOfWork) { _repository = repository; _unitOfWork = unitOfWork; }
    public async Task Handle(ActivatePaymentMethodCommand request, CancellationToken ct)
    { var entity = await _repository.GetByIdAsync(request.Id, ct) ?? throw new KeyNotFoundException("PaymentMethod not found."); entity.Activate(); _repository.Update(entity); await _unitOfWork.SaveChangesAsync(ct); }
}