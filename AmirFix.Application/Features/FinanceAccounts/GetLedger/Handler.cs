using AmirFix.Application.Abstractions.Persistence;
using MediatR;
namespace AmirFix.Application.Features.FinanceAccounts.GetLedger;

public sealed class GetFinanceAccountLedgerHandler : IRequestHandler<GetFinanceAccountLedgerQuery, FinanceAccountLedgerDto>
{
    private readonly IFinanceAccountRepository _accounts;
    private readonly IFinanceAccountTransactionRepository _transactions;
    public GetFinanceAccountLedgerHandler(IFinanceAccountRepository accounts, IFinanceAccountTransactionRepository transactions)
    { _accounts = accounts; _transactions = transactions; }

    public async Task<FinanceAccountLedgerDto> Handle(GetFinanceAccountLedgerQuery request, CancellationToken ct)
    {
        if (request.FromDate.HasValue && request.ToDate.HasValue && request.FromDate.Value.Date > request.ToDate.Value.Date)
            throw new ArgumentException("تاریخ شروع نمی‌تواند بعد از تاریخ پایان باشد.");
        var account = await _accounts.GetByIdAsync(request.AccountId, ct) ?? throw new KeyNotFoundException("حساب یافت نشد.");
        var all = await _transactions.GetByAccountAsync(account.Id, null, null, ct);
        var balance = request.FromDate.HasValue
            ? all.Where(x => x.TransactionDate.Date < request.FromDate.Value.Date).Sum(x => x.Amount)
            : 0m;
        var selected = all.Where(x => (!request.FromDate.HasValue || x.TransactionDate.Date >= request.FromDate.Value.Date) &&
            (!request.ToDate.HasValue || x.TransactionDate.Date <= request.ToDate.Value.Date)).ToList();
        var rows = new List<FinanceAccountLedgerItemDto>();
        foreach (var item in selected)
        {
            balance += item.Amount;
            rows.Add(new(item.Id, item.TransactionDate, item.Type, item.Amount, balance, item.ReferenceId, item.Description));
        }
        return new(account.Id, account.Name, account.OpeningBalance, account.CurrentBalance, rows);
    }
}
