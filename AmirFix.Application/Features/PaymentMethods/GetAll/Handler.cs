
using AmirFix.Application.Abstractions.Persistence;
using AmirFix.Application.Features.PaymentMethods.Common;
using MediatR;
namespace AmirFix.Application.Features.PaymentMethods.GetAll;

public sealed class GetAllPaymentMethodsHandler : IRequestHandler<GetAllPaymentMethodsQuery, IReadOnlyList<PaymentMethodDto>>
{
    private readonly IPaymentMethodRepository _repository; public GetAllPaymentMethodsHandler(IPaymentMethodRepository repository) => _repository = repository;
    public async Task<IReadOnlyList<PaymentMethodDto>> Handle(GetAllPaymentMethodsQuery request, CancellationToken ct) => (await _repository.GetAllAsync(ct)).Select(x => x.ToResponse()).ToList();
}