using AmirFix.Application.Abstractions.Persistence;
using AmirFix.Application.Features.Payments.Common;
using AmirFix.Domain.Entities.Finance;
using MediatR;

namespace AmirFix.Application.Features.Payments.Create;

public sealed class CreatePaymentHandler : IRequestHandler<CreatePaymentCommand, PaymentDto>
{
    private readonly IPaymentRepository _paymentRepository;
    private readonly IPaymentMethodRepository _paymentMethodRepository;
    private readonly IReceivableRepository _receivableRepository;
    private readonly IPayableRepository _payableRepository;
    private readonly IFinancialTransactionRepository _transactionRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IFinanceAccountRepository _accounts;
    private readonly IFinanceAccountTransactionRepository _accountTransactions;

    public CreatePaymentHandler(
        IPaymentRepository payments,
        IPaymentMethodRepository paymentMethods,
        IReceivableRepository receivables,
        IPayableRepository payables,
        IFinancialTransactionRepository transactions,
        IUnitOfWork unitOfWork,
        IFinanceAccountRepository accounts,
        IFinanceAccountTransactionRepository accountTransactions)
    {
        _paymentRepository = payments;
        _paymentMethodRepository = paymentMethods;
        _receivableRepository = receivables;
        _payableRepository = payables;
        _transactionRepository = transactions;
        _unitOfWork = unitOfWork;
        _accounts = accounts;
        _accountTransactions = accountTransactions;
    }

    public async Task<PaymentDto> Handle(CreatePaymentCommand request, CancellationToken cancellationToken)
    {
        if (request.Amount <= 0)
            throw new ArgumentOutOfRangeException(nameof(request.Amount), "Payment amount must be greater than zero.");

        if (!Enum.IsDefined(request.Direction))
            throw new ArgumentOutOfRangeException(nameof(request.Direction));

        if (request.ReceivableId.HasValue && request.PayableId.HasValue)
            throw new InvalidOperationException("A payment cannot be linked to both a receivable and a payable.");

        if (request.Direction == PaymentDirection.Inbound)
        {
            if (request.CustomerId is null || request.SupplierId is not null || request.PayableId is not null)
                throw new InvalidOperationException("An inbound payment must belong to a customer and cannot settle a payable.");
        }
        else
        {
            if (request.SupplierId is null || request.CustomerId is not null || request.ReceivableId is not null)
                throw new InvalidOperationException("An outbound payment must belong to a supplier and cannot settle a receivable.");
        }

        var paymentMethod = await _paymentMethodRepository.GetByIdAsync(request.PaymentMethodId, cancellationToken)
            ?? throw new KeyNotFoundException("Payment method not found.");
        if (!paymentMethod.IsActive)
            throw new InvalidOperationException("The selected payment method is inactive.");

        if (request.ReceivableId is Guid receivableId)
        {
            var receivable = await _receivableRepository.GetByIdAsync(receivableId, cancellationToken)
                ?? throw new KeyNotFoundException("Receivable not found.");
            if (receivable.CustomerId != request.CustomerId)
                throw new InvalidOperationException("The receivable does not belong to the selected customer.");

            var remaining = receivable.Amount - receivable.PaidAmount;
            if (request.Amount > remaining)
                throw new InvalidOperationException("Payment exceeds the remaining receivable balance.");

            receivable.RegisterPayment(request.Amount);
            _receivableRepository.Update(receivable);
        }

        if (request.PayableId is Guid payableId)
        {
            var payable = await _payableRepository.GetByIdAsync(payableId, cancellationToken)
                ?? throw new KeyNotFoundException("Payable not found.");
            if (payable.SupplierId != request.SupplierId)
                throw new InvalidOperationException("The payable does not belong to the selected supplier.");

            var remaining = payable.Amount - payable.PaidAmount;
            if (request.Amount > remaining)
                throw new InvalidOperationException("Payment exceeds the remaining payable balance.");

            payable.RegisterPayment(request.Amount);
            _payableRepository.Update(payable);
        }

        FinanceAccount? financeAccount = null;
        if (request.FinanceAccountId is Guid accountId)
        {
            financeAccount = await _accounts.GetByIdAsync(accountId, cancellationToken)
                ?? throw new KeyNotFoundException("Finance account not found.");
            if (!financeAccount.IsActive) throw new InvalidOperationException("The selected finance account is inactive.");
            if (request.Direction == PaymentDirection.Inbound) financeAccount.RegisterInflow(request.Amount);
            else financeAccount.RegisterOutflow(request.Amount);
            _accounts.Update(financeAccount);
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
            request.Description,
            request.FinanceAccountId);

        await _paymentRepository.AddAsync(payment, cancellationToken);

        var transactionType = request.Direction == PaymentDirection.Inbound
            ? FinancialTransactionType.CustomerPayment
            : FinancialTransactionType.SupplierPayment;

        await _transactionRepository.AddAsync(
            FinancialTransaction.Create(
                request.Amount,
                request.PaymentDate,
                transactionType,
                "Payment",
                payment.Id,
                request.Description),
            cancellationToken);

        if (financeAccount is not null)
        {
            var accountType = request.Direction == PaymentDirection.Inbound
                ? FinanceAccountTransactionType.CustomerReceipt
                : FinanceAccountTransactionType.SupplierPayment;
            await _accountTransactions.AddAsync(FinanceAccountTransaction.Create(
                financeAccount.Id,
                request.Direction == PaymentDirection.Inbound ? request.Amount : -request.Amount,
                request.PaymentDate,
                accountType,
                payment.Id,
                request.Description), cancellationToken);
        }

        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return payment.ToDto();
    }
}