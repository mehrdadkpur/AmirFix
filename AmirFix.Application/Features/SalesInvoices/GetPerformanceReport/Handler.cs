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

    public GetSalesPerformanceReportHandler(
        ISalesInvoiceRepository invoices,
        ISalesInvoiceItemRepository items,
        IProductRepository products,
        ICustomerRepository customers)
    {
        _invoices = invoices;
        _items = items;
        _products = products;
        _customers = customers;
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

        var invoicesTask = _invoices.GetAllAsync(cancellationToken);
        var itemsTask = _items.GetAllAsync(cancellationToken);
        var productsTask = _products.GetAllAsync(cancellationToken);
        var customersTask = _customers.GetAllAsync(cancellationToken);

        await Task.WhenAll(invoicesTask, itemsTask, productsTask, customersTask);

        var invoices = (await invoicesTask)
            .Where(x => x.Status == SalesInvoiceStatus.Confirmed && InRange(x.InvoiceDate))
            .ToList();

        var invoiceIds = invoices.Select(x => x.Id).ToHashSet();
        var invoiceById = invoices.ToDictionary(x => x.Id);
        var items = (await itemsTask)
            .Where(x => invoiceIds.Contains(x.SalesInvoiceId))
            .ToList();

        var productMap = (await productsTask).ToDictionary(x => x.Id);
        var customerMap = (await customersTask).ToDictionary(x => x.Id);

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
            invoices.Count,
            invoices.Count == 0 ? 0 : totalSales / invoices.Count,
            totalQuantity,
            totalDiscount,
            topProducts,
            topCustomers,
            dailySales,
            "فقط فاکتورهای فروش تأییدشده در گزارش محاسبه شده‌اند. این گزارش عملکرد فروش است و سود خالص یا بهای تمام‌شده کالای فروش‌رفته را محاسبه نمی‌کند.");
    }
}
