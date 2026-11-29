using AmirFix.Application.Abstractions.Persistence;
using AmirFix.Domain.Entities.Sales;
using MediatR;

namespace AmirFix.Application.Features.FinancialTransactions.GetProfitLoss;

public sealed class GetProfitLossHandler : IRequestHandler<GetProfitLossQuery, ProfitLossReportDto>
{
    private readonly ISalesInvoiceRepository _sales;
    private readonly IIncomeRepository _incomes;
    private readonly IExpenseRepository _expenses;

    public GetProfitLossHandler(ISalesInvoiceRepository sales, IIncomeRepository incomes, IExpenseRepository expenses)
    {
        _sales = sales;
        _incomes = incomes;
        _expenses = expenses;
    }

    public async Task<ProfitLossReportDto> Handle(GetProfitLossQuery request, CancellationToken cancellationToken)
    {
        if (request.FromDate.HasValue && request.ToDate.HasValue &&
            request.FromDate.Value.Date > request.ToDate.Value.Date)
            throw new ArgumentException("تاریخ شروع نمی‌تواند بعد از تاریخ پایان باشد.");

        var from = request.FromDate?.Date;
        var toExclusive = request.ToDate?.Date.AddDays(1);
        bool InRange(DateTime date) => (!from.HasValue || date >= from.Value) &&
                                       (!toExclusive.HasValue || date < toExclusive.Value);

        var sales = (await _sales.GetAllAsync(cancellationToken))
            .Where(x => x.Status == SalesInvoiceStatus.Confirmed && InRange(x.InvoiceDate)).ToList();
        var incomes = (await _incomes.GetAllAsync(cancellationToken))
            .Where(x => InRange(x.IncomeDate)).ToList();
        var expenses = (await _expenses.GetAllAsync(cancellationToken))
            .Where(x => InRange(x.ExpenseDate)).ToList();

        var salesRevenue = sales.Sum(x => x.TotalAmount);
        var otherIncome = incomes.Sum(x => x.Amount);
        var operatingExpenses = expenses.Sum(x => x.Amount);

        return new ProfitLossReportDto(request.FromDate, request.ToDate, salesRevenue, otherIncome,
            operatingExpenses, salesRevenue + otherIncome - operatingExpenses, sales.Count, false,
            "این گزارش مقدماتی است: بهای تمام‌شده کالای فروش‌رفته و هزینه‌های عملیاتی غیر از هزینه‌های ثبت‌شده محاسبه نشده‌اند. دریافت و پرداخت‌های تسویه‌ای درآمد یا هزینه محسوب نشده‌اند.");
    }
}
