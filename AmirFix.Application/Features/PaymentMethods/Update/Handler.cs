using AmirFix.Application.Abstractions.Persistence;
using MediatR;
namespace AmirFix.Application.Features.PaymentMethods.Update;

public sealed class UpdatePaymentMethodHandler : IRequestHandler<UpdatePaymentMethodCommand>
{
    private readonly IPaymentMethodRepository _repository; private readonly IUnitOfWork _unitOfWork;
    public UpdatePaymentMethodHandler(IPaymentMethodRepository repository, IUnitOfWork unitOfWork) { _repository = repository; _unitOfWork = unitOfWork; }
    public async Task Handle(UpdatePaymentMethodCommand request, CancellationToken ct)
    { var entity = await _repository.GetByIdAsync(request.Id, ct) ?? throw new KeyNotFoundException("PaymentMethod not found."); entity.Update(request.Name); _repository.Update(entity); await _unitOfWork.SaveChangesAsync(ct); }
}