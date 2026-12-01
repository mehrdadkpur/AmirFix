using AmirFix.Application.Abstractions.Persistence;
using MediatR;

namespace AmirFix.Application.Features.FinancialTransactions.GetDueReport;

public sealed class GetDueReportHandler : IRequestHandler<GetDueReportQuery, DueReportDto>
{
    private readonly IReceivableRepository _receivables;
    private readonly IPayableRepository _payables;
    private readonly ICustomerRepository _customers;
    private readonly ISupplierRepository _suppliers;

    public GetDueReportHandler(IReceivableRepository receivables, IPayableRepository payables,
        ICustomerRepository customers, ISupplierRepository suppliers)
    {
        _receivables = receivables;
        _payables = payables;
        _customers = customers;
        _suppliers = suppliers;
    }

    public async Task<DueReportDto> Handle(GetDueReportQuery request, CancellationToken cancellationToken)
    {
        var asOf = (request.AsOfDate ?? DateTime.Today).Date;
        var receivables = (await _receivables.GetAllAsync(cancellationToken))
            .Where(x => x.Amount > x.PaidAmount).ToList();
        var payables = (await _payables.GetAllAsync(cancellationToken))
            .Where(x => x.Amount > x.PaidAmount).ToList();
        var customersTask = _customers.GetAllAsync(cancellationToken);
        var suppliersTask = _suppliers.GetAllAsync(cancellationToken);
        await Task.WhenAll(customersTask, suppliersTask);
        var customerNames = customersTask.Result.ToDictionary(x => x.Id, x => $"{x.FirstName} {x.LastName}".Trim());
        var supplierNames = suppliersTask.Result.ToDictionary(x => x.Id, x => x.Name);

        var items = receivables.Select(x => new DueItemDto(
                x.Id, "دریافتنی", x.CustomerId, customerNames.GetValueOrDefault(x.CustomerId, "مشتری حذف‌شده"), x.Amount, x.PaidAmount,
                x.Amount - x.PaidAmount, x.DueDate, Math.Max(0, (asOf - x.DueDate.Date).Days), x.Description))
            .Concat(payables.Select(x => new DueItemDto(
                x.Id, "پرداختنی", x.SupplierId, supplierNames.GetValueOrDefault(x.SupplierId, "تأمین‌کننده حذف‌شده"), x.Amount, x.PaidAmount,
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
