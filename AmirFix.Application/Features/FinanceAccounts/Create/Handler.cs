using AmirFix.Application.Abstractions.Persistence;
using AmirFix.Application.Features.FinanceAccounts.Common;
using AmirFix.Domain.Entities.Finance;
using MediatR;
namespace AmirFix.Application.Features.FinanceAccounts.Create;

public sealed class CreateFinanceAccountHandler : IRequestHandler<CreateFinanceAccountCommand, FinanceAccountDto>
{
    private readonly IFinanceAccountRepository _accounts;
    private readonly IFinanceAccountTransactionRepository _transactions;
    private readonly IUnitOfWork _unitOfWork;
    public CreateFinanceAccountHandler(IFinanceAccountRepository accounts, IFinanceAccountTransactionRepository transactions, IUnitOfWork unitOfWork)
    { _accounts = accounts; _transactions = transactions; _unitOfWork = unitOfWork; }

    public async Task<FinanceAccountDto> Handle(CreateFinanceAccountCommand request, CancellationToken ct)
    {
        var account = FinanceAccount.Create(request.Name, request.Type, request.OpeningBalance, request.BankName, request.AccountNumber, request.Iban);
        await _accounts.AddAsync(account, ct);
        if (request.OpeningBalance != 0)
            await _transactions.AddAsync(FinanceAccountTransaction.Create(account.Id, request.OpeningBalance,
                DateTime.UtcNow, FinanceAccountTransactionType.OpeningBalance, account.Id, "موجودی اولیه"), ct);
        await _unitOfWork.SaveChangesAsync(ct);
        return FinanceAccountDto.From(account);
    }
}
