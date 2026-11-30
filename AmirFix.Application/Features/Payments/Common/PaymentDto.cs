
using AmirFix.Domain.Entities.Finance;

namespace AmirFix.Application.Features.Payments.Common
{
    public sealed record PaymentDto(
        Guid Id,
        Guid? CustomerId,
        Guid? SupplierId,
        Guid? ReceivableId,
        Guid? PayableId,
        decimal Amount,
        DateTime PaymentDate,
        PaymentDirection Direction,
        Guid PaymentMethodId,
        string? ReferenceNumber,
        string? Description,
        Guid? FinanceAccountId
        );
}
