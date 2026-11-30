using AmirFix.Application.Features.Payments.Common;
using AmirFix.Domain.Entities.Finance;
using MediatR;
namespace AmirFix.Application.Features.Payments.Create;

public sealed record CreatePaymentCommand(
    Guid? CustomerId, 
    Guid? SupplierId, 
    decimal Amount, 
    DateTime PaymentDate, 
    PaymentDirection Direction, 
    Guid PaymentMethodId, 
    string? ReferenceNumber, 
    string? Description, 
    Guid? ReceivableId, 
    Guid? PayableId, Guid? FinanceAccountId = null) : IRequest<PaymentDto>;
