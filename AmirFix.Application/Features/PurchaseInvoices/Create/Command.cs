using MediatR;
namespace AmirFix.Application.Features.PurchaseInvoices.Create;

public sealed record CreatePurchaseInvoiceCommand(Guid SupplierId, Guid WarehouseId, string InvoiceNumber, DateTime InvoiceDate, string? Notes) : IRequest<Guid>;
