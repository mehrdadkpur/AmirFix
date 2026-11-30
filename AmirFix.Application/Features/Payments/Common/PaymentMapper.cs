using AmirFix.Domain.Entities.Finance;

namespace AmirFix.Application.Features.Payments.Common
{
    public static class PaymentMapper
    {
        public static PaymentDto ToDto(this Payment payment)
        {
            return new PaymentDto(
                payment.Id,
                payment?.CustomerId,
                payment?.SupplierId,
                payment?.ReceivableId,
                payment?.PayableId,
                payment.Amount,
                payment.PaymentDate,
                payment.Direction,
                payment.PaymentMethodId,
                payment?.ReferenceNumber,
                payment?.Description,
                payment.FinanceAccountId
                );
        }
    }
}
