using MediatR;

namespace AmirFix.Application.Features.FinancialTransactions.GetDueReport;

public sealed record DueItemDto(Guid Id, string PartyType, Guid PartyId, string PartyName, decimal OriginalAmount, decimal PaidAmount, decimal RemainingAmount, DateTime DueDate, int DaysOverdue, string? Description);
public sealed record DueReportDto(DateTime AsOfDate, decimal TotalReceivable, decimal TotalPayable, decimal OverdueReceivable, decimal OverduePayable, IReadOnlyList<DueItemDto> Items);
public sealed record GetDueReportQuery(DateTime? AsOfDate = null) : IRequest<DueReportDto>;
