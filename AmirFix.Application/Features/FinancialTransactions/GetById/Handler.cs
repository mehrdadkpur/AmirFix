using AmirFix.Application.Abstractions.Persistence;
using AmirFix.Domain.Entities.Finance;
using MediatR;
namespace AmirFix.Application.Features.FinancialTransactions.GetById;

public sealed class GetFinancialTransactionByIdHandler : IRequestHandler<GetFinancialTransactionByIdQuery, FinancialTransaction?> { private readonly IFinancialTransactionRepository _r; public GetFinancialTransactionByIdHandler(IFinancialTransactionRepository r) => _r = r; public Task<FinancialTransaction?> Handle(GetFinancialTransactionByIdQuery x, CancellationToken ct) => _r.GetByIdAsync(x.Id, ct); }
