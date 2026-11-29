using AmirFix.Application.Abstractions.Persistence;
using MediatR;

namespace AmirFix.Application.Features.FinancialTransactions.GetDueReport;

public sealed class GetDueReportHandler : IRequestHandler<GetDueReportQuery, DueReportDto>
{
    private readonly IReceivableRepository _receivables;
    private readonly IPayableRepository _payables;

    public GetDueReportHandler(IReceivableRepository receivables, IPayableRepository payables)
    {
        _receivables = receivables;
        _payables = payables;
    }

    public async Task<DueReportDto> Handle(GetDueReportQuery request, CancellationToken cancellationToken)
    {
        var asOf = (request.AsOfDate ?? DateTime.Today).Date;
        var receivables = (await _receivables.GetAllAsync(cancellationToken))
            .Where(x => x.Amount > x.PaidAmount).ToList();
        var payables = (await _payables.GetAllAsync(cancellationToken))
            .Where(x => x.Amount > x.PaidAmount).ToList();

        var items = receivables.Select(x => new DueItemDto(
                x.Id, "دریافتنی", x.CustomerId, x.Amount, x.PaidAmount,
                x.Amount - x.PaidAmount, x.DueDate, Math.Max(0, (asOf - x.DueDate.Date).Days), x.Description))
            .Concat(payables.Select(x => new DueItemDto(
                x.Id, "پرداختنی", x.SupplierId, x.Amount, x.PaidAmount,
                x.Amount - x.PaidAmount, x.DueDate, Math.Max(0, (asOf - x.DueDate.Date).Days), x.Description)))
            .OrderByDescending(x => x.DaysOverdue)
            .ThenBy(x => x.DueDate)
            .ToList();

        return new DueReportDto(asOf,
            receivables.Sum(x => x.Amount - x.PaidAmount),
            payables.Sum(x => x.Amount - x.PaidAmount),
            items.Where(x => x.PartyType == "دریافتنی" && x.DaysOverdue > 0).Sum(x => x.RemainingAmount),
            items.Where(x => x.PartyType == "پرداختنی" && x.DaysOverdue > 0).Sum(x => x.RemainingAmount),
            items);
    }
}
