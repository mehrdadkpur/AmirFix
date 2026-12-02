using AmirFix.Application.Abstractions.Persistence;
using AmirFix.Domain.Entities.Sales;
using MediatR;

namespace AmirFix.Application.Features.FinancialTransactions.GetProfitLoss;

public sealed class GetProfitLossHandler : IRequestHandler<GetProfitLossQuery, ProfitLossReportDto>
{
    private readonly ISalesInvoiceRepository _sales;
    private readonly IIncomeRepository _incomes;
    private readonly IExpenseRepository _expenses;
    private readonly ISalesInvoiceItemRepository _salesItems;
    private readonly IInventoryCostingService _costing;

    public GetProfitLossHandler(ISalesInvoiceRepository sales, IIncomeRepository incomes, IExpenseRepository expenses,
        ISalesInvoiceItemRepository salesItems, IInventoryCostingService costing)
    {
        _sales = sales;
        _incomes = incomes;
        _expenses = expenses;
        _salesItems = salesItems;
        _costing = costing;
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
        var salesIds = sales.Select(x => x.Id).ToHashSet();
        var salesItems = (await _salesItems.GetAllAsync(cancellationToken)).Where(x => salesIds.Contains(x.SalesInvoiceId)).ToList();
        var costByItem = await _costing.GetConsumptionTotalsAsync("SalesInvoiceItem", salesItems.Select(x => x.Id).ToArray(), cancellationToken);
        var costOfGoodsSold = salesItems.Sum(x => costByItem.GetValueOrDefault(x.Id));
        var uncostedItems = salesItems.Count(x => !costByItem.ContainsKey(x.Id));

        var incomes = (await _incomes.GetAllAsync(cancellationToken))
            .Where(x => InRange(x.IncomeDate)).ToList();
        var expenses = (await _expenses.GetAllAsync(cancellationToken))
            .Where(x => InRange(x.ExpenseDate)).ToList();

        var salesRevenue = sales.Sum(x => x.TotalAmount);
        var otherIncome = incomes.Sum(x => x.Amount);
        var operatingExpenses = expenses.Sum(x => x.Amount);

        var grossProfit = salesRevenue - costOfGoodsSold;
        var operatingResult = grossProfit + otherIncome - operatingExpenses;
        var note = uncostedItems == 0
            ? "بهای تمام‌شده بر اساس تخصیص‌های FIFO ثبت‌شده محاسبه شده است. هزینه‌های عملیاتی فقط شامل هزینه‌های ثبت‌شده در سیستم هستند؛ دریافت و پرداخت‌های تسویه‌ای درآمد یا هزینه محسوب نشده‌اند."
            : $"هشدار: برای {uncostedItems} قلم فروش، تخصیص FIFO وجود ندارد (احتمالاً فروش قبل از شروع FIFO یا داده قدیمی). سود ناخالص و نتیجه عملیاتی کامل نیستند. هزینه‌های عملیاتی نیز فقط شامل هزینه‌های ثبت‌شده هستند.";
        return new ProfitLossReportDto(request.FromDate, request.ToDate, salesRevenue, costOfGoodsSold,
            grossProfit, otherIncome, operatingExpenses, operatingResult, sales.Count, uncostedItems, true, note);
    }
}
