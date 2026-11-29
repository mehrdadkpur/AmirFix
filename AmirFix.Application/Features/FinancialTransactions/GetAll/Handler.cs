using AmirFix.Application.Abstractions.Persistence;
using AmirFix.Domain.Entities.Finance;
using MediatR;
namespace AmirFix.Application.Features.FinancialTransactions.GetAll;

public sealed class GetAllFinancialTransactionsHandler : IRequestHandler<GetAllFinancialTransactionsQuery, IReadOnlyList<FinancialTransaction>> { private readonly IFinancialTransactionRepository _r; public GetAllFinancialTransactionsHandler(IFinancialTransactionRepository r) => _r = r; public Task<IReadOnlyList<FinancialTransaction>> Handle(GetAllFinancialTransactionsQuery x, CancellationToken ct) => _r.GetAllAsync(ct); }
