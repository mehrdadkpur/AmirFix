using MediatR;

namespace AmirFix.Application.Features.SalesInvoices.GetPerformanceReport;

public sealed record SalesProductPerformanceDto(
    Guid ProductId,
    string ProductName,
    string ProductCode,
    decimal QuantitySold,
    decimal SalesAmount,
    decimal CostOfGoodsSold,
    decimal GrossProfit,
    int InvoiceCount);

public sealed record SalesCustomerPerformanceDto(
    Guid CustomerId,
    string CustomerName,
    int InvoiceCount,
    decimal SalesAmount);

public sealed record SalesDailyPerformanceDto(
    DateTime Date,
    decimal SalesAmount,
    int InvoiceCount);

public sealed record SalesPerformanceReportDto(
    DateTime? FromDate,
    DateTime? ToDate,
    decimal TotalSales,
    decimal CostOfGoodsSold,
    decimal GrossProfit,
    int UncostedSalesItemCount,
    int InvoiceCount,
    decimal AverageInvoiceAmount,
    decimal TotalQuantitySold,
    decimal TotalDiscount,
    IReadOnlyList<SalesProductPerformanceDto> TopProducts,
    IReadOnlyList<SalesCustomerPerformanceDto> TopCustomers,
    IReadOnlyList<SalesDailyPerformanceDto> DailySales,
    string Note);

public sealed record GetSalesPerformanceReportQuery(
    DateTime? FromDate = null,
    DateTime? ToDate = null) : IRequest<SalesPerformanceReportDto>;
