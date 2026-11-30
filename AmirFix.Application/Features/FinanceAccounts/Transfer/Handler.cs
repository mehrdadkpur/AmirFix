using AmirFix.Application.Abstractions.Persistence;
using AmirFix.Domain.Entities.Finance;
using MediatR;
namespace AmirFix.Application.Features.FinanceAccounts.Transfer;

public sealed class TransferFinanceAccountHandler : IRequestHandler<TransferFinanceAccountCommand, Guid>
{
    private readonly IFinanceAccountRepository _accounts;
    private readonly IFinanceAccountTransactionRepository _transactions;
    private readonly IUnitOfWork _unitOfWork;
    public TransferFinanceAccountHandler(IFinanceAccountRepository accounts, IFinanceAccountTransactionRepository transactions, IUnitOfWork unitOfWork)
    { _accounts = accounts; _transactions = transactions; _unitOfWork = unitOfWork; }

    public async Task<Guid> Handle(TransferFinanceAccountCommand request, CancellationToken ct)
    {
        if (request.FromAccountId == request.ToAccountId) throw new InvalidOperationException("مبدأ و مقصد انتقال باید متفاوت باشند.");
        if (request.Amount <= 0) throw new ArgumentOutOfRangeException(nameof(request.Amount));
        var from = await _accounts.GetByIdAsync(request.FromAccountId, ct) ?? throw new KeyNotFoundException("حساب مبدأ یافت نشد.");
        var to = await _accounts.GetByIdAsync(request.ToAccountId, ct) ?? throw new KeyNotFoundException("حساب مقصد یافت نشد.");
        if (!from.IsActive || !to.IsActive) throw new InvalidOperationException("حساب مبدأ و مقصد باید فعال باشند.");
        from.RegisterOutflow(request.Amount);
        to.RegisterInflow(request.Amount);
        _accounts.Update(from); _accounts.Update(to);
        var transferId = Guid.NewGuid();
        await _transactions.AddAsync(FinanceAccountTransaction.Create(from.Id, -request.Amount, request.TransferDate,
            FinanceAccountTransactionType.TransferOut, transferId, request.Description ?? "انتقال وجه"), ct);
        await _transactions.AddAsync(FinanceAccountTransaction.Create(to.Id, request.Amount, request.TransferDate,
            FinanceAccountTransactionType.TransferIn, transferId, request.Description ?? "انتقال وجه"), ct);
        await _unitOfWork.SaveChangesAsync(ct);
        return transferId;
    }
}
