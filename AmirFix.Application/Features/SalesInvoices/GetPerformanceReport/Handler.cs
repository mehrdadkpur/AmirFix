using AmirFix.Application.Abstractions.Persistence;
using AmirFix.Domain.Entities.Sales;
using MediatR;

namespace AmirFix.Application.Features.SalesInvoices.GetPerformanceReport;

public sealed class GetSalesPerformanceReportHandler
    : IRequestHandler<GetSalesPerformanceReportQuery, SalesPerformanceReportDto>
{
    private readonly ISalesInvoiceRepository _invoices;
    private readonly ISalesInvoiceItemRepository _items;
    private readonly IProductRepository _products;
    private readonly ICustomerRepository _customers;
    private readonly IInventoryCostingService _costing;

    public GetSalesPerformanceReportHandler(
        ISalesInvoiceRepository invoices,
        ISalesInvoiceItemRepository items,
        IProductRepository products,
        ICustomerRepository customers,
        IInventoryCostingService costing)
    {
        _invoices = invoices;
        _items = items;
        _products = products;
        _customers = customers;
        _costing = costing;
    }

    public async Task<SalesPerformanceReportDto> Handle(
        GetSalesPerformanceReportQuery request,
        CancellationToken cancellationToken)
    {
        if (request.FromDate.HasValue && request.ToDate.HasValue &&
            request.FromDate.Value.Date > request.ToDate.Value.Date)
            throw new ArgumentException("تاریخ شروع نمی‌تواند بعد از تاریخ پایان باشد.");

        var from = request.FromDate?.Date;
        var toExclusive = request.ToDate?.Date.AddDays(1);

        bool InRange(DateTime date) =>
            (!from.HasValue || date >= from.Value) &&
            (!toExclusive.HasValue || date < toExclusive.Value);

        // Repositories share the scoped EF Core DbContext; execute queries sequentially.
        var allInvoices = await _invoices.GetAllAsync(cancellationToken);
        var allItems = await _items.GetAllAsync(cancellationToken);
        var allProducts = await _products.GetAllAsync(cancellationToken);
        var allCustomers = await _customers.GetAllAsync(cancellationToken);

        var invoices = allInvoices
            .Where(x => x.Status == SalesInvoiceStatus.Confirmed && InRange(x.InvoiceDate))
            .ToList();

        var invoiceIds = invoices.Select(x => x.Id).ToHashSet();
        var invoiceById = invoices.ToDictionary(x => x.Id);
        var items = allItems
            .Where(x => invoiceIds.Contains(x.SalesInvoiceId))
            .ToList();

        var productMap = allProducts.ToDictionary(x => x.Id);
        var customerMap = allCustomers.ToDictionary(x => x.Id);

        var costByItem = await _costing.GetConsumptionTotalsAsync("SalesInvoiceItem", items.Select(x => x.Id).ToArray(), cancellationToken);
        var totalCost = items.Sum(x => costByItem.GetValueOrDefault(x.Id));
        var uncostedItems = items.Count(x => !costByItem.ContainsKey(x.Id));
        var totalSales = invoices.Sum(x => x.TotalAmount);
        var totalQuantity = items.Sum(x => x.Quantity);
        var totalDiscount = items.Sum(x => x.DiscountAmount);

        var topProducts = items
            .GroupBy(x => x.ProductId)
            .Select(group =>
            {
                productMap.TryGetValue(group.Key, out var product);
                return new SalesProductPerformanceDto(
                    group.Key,
                    product?.Name ?? "کالای حذف‌شده",
                    product?.Code ?? "—",
                    group.Sum(x => x.Quantity),
                    group.Sum(x => x.TotalAmount),
                    group.Sum(x => costByItem.GetValueOrDefault(x.Id)),
                    group.Sum(x => x.TotalAmount) - group.Sum(x => costByItem.GetValueOrDefault(x.Id)),
                    group.Select(x => x.SalesInvoiceId).Distinct().Count());
            })
            .OrderByDescending(x => x.SalesAmount)
            .ThenByDescending(x => x.QuantitySold)
            .Take(10)
            .ToList();

        var topCustomers = invoices
            .GroupBy(x => x.CustomerId)
            .Select(group =>
            {
                customerMap.TryGetValue(group.Key, out var customer);
                return new SalesCustomerPerformanceDto(
                    group.Key,
                    customer is null
                        ? "مشتری حذف‌شده"
                        : $"{customer.FirstName} {customer.LastName}".Trim(),
                    group.Count(),
                    group.Sum(x => x.TotalAmount));
            })
            .OrderByDescending(x => x.SalesAmount)
            .Take(10)
            .ToList();

        var dailySales = invoices
            .GroupBy(x => x.InvoiceDate.Date)
            .Select(group => new SalesDailyPerformanceDto(
                group.Key,
                group.Sum(x => x.TotalAmount),
                group.Count()))
            .OrderBy(x => x.Date)
            .ToList();

        return new SalesPerformanceReportDto(
            request.FromDate,
            request.ToDate,
            totalSales,
            totalCost,
            totalSales - totalCost,
            uncostedItems,
            invoices.Count,
            invoices.Count == 0 ? 0 : totalSales / invoices.Count,
            totalQuantity,
            totalDiscount,
            topProducts,
            topCustomers,
            dailySales,
            uncostedItems == 0
                ? "بهای تمام‌شده بر اساس تخصیص‌های FIFO ثبت‌شده محاسبه شده است. سود ناخالص برابر فروش خالص اقلام منهای بهای تمام‌شده است؛ هزینه‌های عملیاتی در این گزارش منظور نشده‌اند."
                : $"بهای تمام‌شده برای {uncostedItems} قلم فروش تخصیص FIFO ندارد (احتمالاً فروش قبل از شروع FIFO یا داده قدیمی). سود ناخالص فعلاً فقط بر اساس اقلام دارای بهای ثبت‌شده محاسبه شده و کامل نیست."));
    }
}
