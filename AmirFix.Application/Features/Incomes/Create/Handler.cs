using AmirFix.Application.Abstractions.Persistence;
using AmirFix.Domain.Entities.Finance;
using MediatR;
namespace AmirFix.Application.Features.Incomes.Create;

public sealed class CreateIncomeHandler : IRequestHandler<CreateIncomeCommand, Guid> { private readonly IIncomeRepository _incomes; private readonly IFinancialTransactionRepository _transactions; private readonly IUnitOfWork _u; public CreateIncomeHandler(IIncomeRepository incomes, IFinancialTransactionRepository transactions, IUnitOfWork u) { _incomes = incomes; _transactions = transactions; _u = u; } public async Task<Guid> Handle(CreateIncomeCommand x, CancellationToken ct) { if (x.Amount <= 0) throw new ArgumentOutOfRangeException(nameof(x.Amount)); var e = Income.Create(x.Title, x.Amount, x.IncomeDate, x.Description); await _incomes.AddAsync(e, ct); await _transactions.AddAsync(FinancialTransaction.Create(x.Amount, x.IncomeDate, FinancialTransactionType.Income, "Income", e.Id, x.Description), ct); await _u.SaveChangesAsync(ct); return e.Id; } }
