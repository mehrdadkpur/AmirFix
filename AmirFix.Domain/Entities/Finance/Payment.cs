namespace AmirFix.Domain.Entities.Finance;

public enum PaymentDirection { Inbound = 1, Outbound = 2 }
public class Payment : BaseEntity
{
    public Guid? CustomerId { get; private set; }
    public Guid? SupplierId { get; private set; }
    public Guid? ReceivableId { get; private set; }
    public Guid? PayableId { get; private set; }
    public decimal Amount { get; private set; }
    public DateTime PaymentDate { get; private set; }
    public PaymentDirection Direction { get; private set; }
    public Guid PaymentMethodId { get; private set; }
    public Guid? FinanceAccountId { get; private set; }
    public string? ReferenceNumber { get; private set; }
    public string? Description { get; private set; }

    private Payment() { }

    private Payment(
        Guid? customerId,
        Guid? supplierId,
        Guid? receivableId,
        Guid? payableId,
        decimal amount,
        DateTime date,
        PaymentDirection direction,
        Guid method,
        string? reference = null,
        string? description = null,
        Guid? financeAccountId = null
        )
    {
        CustomerId = customerId;
        SupplierId = supplierId;
        ReceivableId = receivableId;
        PayableId = payableId;
        Amount = amount;
        PaymentDate = date;
        Direction = direction;
        PaymentMethodId= method;
        FinanceAccountId = financeAccountId;
        ReferenceNumber = reference;
        Description = description;

    }
    public static Payment Create(
        Guid? customerId, 
        Guid? supplierId,
        Guid? receivableId,
        Guid? payableId,
        decimal amount, 
        DateTime date, 
        PaymentDirection direction, 
        Guid method, 
        string? reference = null, 
        string? description = null,
        Guid? financeAccountId = null
        )
    {
        var payment = new Payment(
            customerId, 
            supplierId,
            receivableId,
            payableId,
            amount, 
            date, 
            direction, 
            method, 
            reference, 
            description,
            financeAccountId);

        return payment;
    }
}