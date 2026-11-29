using MediatR;
namespace AmirFix.Application.Features.SalesInvoices.Create;

public sealed record CreateSalesInvoiceCommand(Guid CustomerId, Guid WarehouseId, string InvoiceNumber, DateTime InvoiceDate, string? Notes) : IRequest<Guid>;
