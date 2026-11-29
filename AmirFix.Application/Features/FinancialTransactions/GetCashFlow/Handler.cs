using AmirFix.Application.Abstractions.Persistence;
using AmirFix.Domain.Entities.Finance;
using MediatR;

namespace AmirFix.Application.Features.FinancialTransactions.GetCashFlow;

public sealed class GetCashFlowHandler : IRequestHandler<GetCashFlowQuery, CashFlowReportDto>
{
    private readonly IFinancialTransactionRepository _transactions;

    public GetCashFlowHandler(IFinancialTransactionRepository transactions)
        => _transactions = transactions;

    public async Task<CashFlowReportDto> Handle(GetCashFlowQuery request, CancellationToken cancellationToken)
    {
        if (request.FromDate.HasValue && request.ToDate.HasValue &&
            request.FromDate.Value.Date > request.ToDate.Value.Date)
            throw new ArgumentException("تاریخ شروع نمی‌تواند بعد از تاریخ پایان باشد.");

        var from = request.FromDate?.Date;
        var toExclusive = request.ToDate?.Date.AddDays(1);

        var entries = (await _transactions.GetAllAsync(cancellationToken))
            .Where(x => (!from.HasValue || x.TransactionDate >= from.Value) &&
                        (!toExclusive.HasValue || x.TransactionDate < toExclusive.Value))
            .OrderBy(x => x.TransactionDate)
            .ToList();

        static (string Category, string Direction)? Classify(FinancialTransactionType type)
            => type switch
            {
                FinancialTransactionType.Income => ("درآمد متفرقه", "ورودی"),
                FinancialTransactionType.Expense => ("هزینه", "خروجی"),
                FinancialTransactionType.CustomerPayment => ("دریافت از مشتری", "ورودی"),
                FinancialTransactionType.SupplierPayment => ("پرداخت به تأمین‌کننده", "خروجی"),
                _ => null
            };

        var classified = entries
            .Select(x => new { Entry = x, Classification = Classify(x.Type) })
            .Where(x => x.Classification.HasValue)
            .Select(x => new
            {
                x.Entry,
                Category = x.Classification!.Value.Category,
                Direction = x.Classification.Value.Direction
            })
            .ToList();

        var inflows = classified.Where(x => x.Direction == "ورودی").Sum(x => x.Entry.Amount);
        var outflows = classified.Where(x => x.Direction == "خروجی").Sum(x => x.Entry.Amount);

        var breakdown = classified
            .GroupBy(x => new { x.Category, x.Direction })
            .OrderBy(x => x.Key.Direction == "ورودی" ? 0 : 1)
            .ThenBy(x => x.Key.Category)
            .Select(x => new CashFlowBreakdownDto(
                x.Key.Category, x.Key.Direction, x.Sum(y => y.Entry.Amount), x.Count()))
            .ToList();

        var transactions = classified
            .Select(x => new CashFlowTransactionDto(
                x.Entry.Id, x.Entry.TransactionDate, x.Category, x.Direction,
                x.Entry.Amount, x.Entry.ReferenceType, x.Entry.ReferenceId, x.Entry.Description))
            .ToList();

        return new CashFlowReportDto(
            request.FromDate, request.ToDate, inflows, outflows, inflows - outflows,
            breakdown, transactions);
    }
}
