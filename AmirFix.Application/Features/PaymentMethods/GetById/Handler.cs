using AmirFix.Application.Abstractions.Persistence;
using AmirFix.Application.Features.PaymentMethods.Common;
using MediatR;
namespace AmirFix.Application.Features.PaymentMethods.GetById;

public sealed class GetPaymentMethodByIdHandler : IRequestHandler<GetPaymentMethodByIdQuery, PaymentMethodDto?>
{
    private readonly IPaymentMethodRepository _repository;
    public GetPaymentMethodByIdHandler(IPaymentMethodRepository repository) => _repository = repository;
    public async Task<PaymentMethodDto?> Handle(GetPaymentMethodByIdQuery request, CancellationToken ct)
    { var entity = await _repository.GetByIdAsync(request.Id, ct); return entity?.ToResponse(); }
}