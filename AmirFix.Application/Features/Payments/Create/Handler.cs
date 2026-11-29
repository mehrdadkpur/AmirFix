using AmirFix.Application.Abstractions.Persistence;
using AmirFix.Application.Features.Payments.Common;
using AmirFix.Domain.Entities.Finance;
using MediatR;
namespace AmirFix.Application.Features.Payments.Create;

public sealed class CreatePaymentHandler : IRequestHandler<CreatePaymentCommand, PaymentDto> 
{ 
    private readonly IPaymentRepository _paymentRepository; 
    private readonly IReceivableRepository _receivableRepository; 
    private readonly IPayableRepository _payableRepository; 
    private readonly IFinancialTransactionRepository _transactionRepository; 
    private readonly IUnitOfWork _unitOfWork; 
    public CreatePaymentHandler(
        IPaymentRepository payments, 
        IReceivableRepository receivables, 
        IPayableRepository payables, 
        IFinancialTransactionRepository transactions, 
        IUnitOfWork unitOfWork
        ) 
    {   _paymentRepository = payments; 
        _receivableRepository = receivables; 
        _payableRepository = payables; 
        _transactionRepository = transactions; 
        _unitOfWork = unitOfWork; 
    } 
    public async Task<PaymentDto> Handle(CreatePaymentCommand request, CancellationToken cancellationToken) 
    { 
        if (request.Amount <= 0) 
            throw new ArgumentOutOfRangeException(nameof(request.Amount)); 
        
        if (request.Direction == PaymentDirection.Inbound && request.CustomerId is null) 
            throw new InvalidOperationException("Customer is required for inbound payment."); 
        
        if (request.Direction == PaymentDirection.Outbound && request.SupplierId is null) 
            throw new InvalidOperationException("Supplier is required for outbound payment."); 
        
        if (request.ReceivableId is Guid rid) 
        { 
            var r = await _receivableRepository.GetByIdAsync(rid, cancellationToken) ?? 
                throw new KeyNotFoundException("Receivable not found."); 
            if (r.PaidAmount + request.Amount > r.Amount) throw new InvalidOperationException("Payment exceeds receivable balance."); 
            r.RegisterPayment(request.Amount); 
        } 
        
        if (request.PayableId is Guid pid) 
        { 
            var p = await _payableRepository.GetByIdAsync(pid, cancellationToken) ?? 
                throw new KeyNotFoundException("Payable not found."); 
            if (p.PaidAmount + request.Amount > p.Amount) 
                throw new InvalidOperationException("Payment exceeds payable balance."); 
            p.RegisterPayment(request.Amount); _payableRepository.Update(p); 
        } 
        var payment = Payment.Create(
            request.CustomerId,
            request.SupplierId,
            request.ReceivableId,
            request.PayableId,
            request.Amount,
            request.PaymentDate,
            request.Direction,
            request.PaymentMethodId,
            request.ReferenceNumber,
            request.Description); 
        
        await _paymentRepository.AddAsync(payment, cancellationToken); 
        
        var type = request.Direction == PaymentDirection.Inbound ? FinancialTransactionType.CustomerPayment : FinancialTransactionType.SupplierPayment; 
        
        await _transactionRepository.AddAsync(FinancialTransaction.Create(request.Amount, request.PaymentDate, type, "Payment", payment.Id, request.Description), cancellationToken); 
        
        await _unitOfWork.SaveChangesAsync(cancellationToken); 
        
        return payment.ToDto(); 
    } 
}

