using MediatR;

namespace AmirFix.Application.Features.FinancialTransactions.GetCashFlow;

public sealed record GetCashFlowQuery(DateTime? FromDate, DateTime? ToDate) : IRequest<CashFlowReportDto>;

public sealed record CashFlowReportDto(
    DateTime? FromDate,
    DateTime? ToDate,
    decimal TotalInflows,
    decimal TotalOutflows,
    decimal NetCashFlow,
    IReadOnlyList<CashFlowBreakdownDto> Breakdown,
    IReadOnlyList<CashFlowTransactionDto> Transactions);

public sealed record CashFlowBreakdownDto(string Category, string Direction, decimal Amount, int Count);

public sealed record CashFlowTransactionDto(
    Guid Id,
    DateTime TransactionDate,
    string Category,
    string Direction,
    decimal Amount,
    string? ReferenceType,
    Guid? ReferenceId,
    string? Description);
