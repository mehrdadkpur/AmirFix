using AmirFix.Application.Abstractions.Persistence;
using AmirFix.Domain.Entities.Finance;
using MediatR;
namespace AmirFix.Application.Features.Payments.GetById;

public sealed class GetPaymentByIdHandler : IRequestHandler<GetPaymentByIdQuery, Payment?> { private readonly IPaymentRepository _r; public GetPaymentByIdHandler(IPaymentRepository r) => _r = r; public Task<Payment?> Handle(GetPaymentByIdQuery x, CancellationToken ct) => _r.GetByIdAsync(x.Id, ct); }
