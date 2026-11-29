using AmirFix.Application.Abstractions.Persistence;
using MediatR;
namespace AmirFix.Application.Features.PaymentMethods.Deactivate;

public sealed class DeactivatePaymentMethodHandler : IRequestHandler<DeactivatePaymentMethodCommand>
{
    private readonly IPaymentMethodRepository _repository; private readonly IUnitOfWork _unitOfWork;
    public DeactivatePaymentMethodHandler(IPaymentMethodRepository repository, IUnitOfWork unitOfWork) { _repository = repository; _unitOfWork = unitOfWork; }
    public async Task Handle(DeactivatePaymentMethodCommand request, CancellationToken ct)
    { var entity = await _repository.GetByIdAsync(request.Id, ct) ?? throw new KeyNotFoundException("PaymentMethod not found."); entity.Deactivate(); _repository.Update(entity); await _unitOfWork.SaveChangesAsync(ct); }
}