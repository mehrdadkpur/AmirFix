using AmirFix.Application.Abstractions.Persistence;
using AmirFix.Domain.Entities.Finance;
using MediatR;
namespace AmirFix.Application.Features.Payments.GetAll;

public sealed class GetAllPaymentsHandler : IRequestHandler<GetAllPaymentsQuery, IReadOnlyList<Payment>> { private readonly IPaymentRepository _r; public GetAllPaymentsHandler(IPaymentRepository r) => _r = r; public Task<IReadOnlyList<Payment>> Handle(GetAllPaymentsQuery x, CancellationToken ct) => _r.GetAllAsync(ct); }
