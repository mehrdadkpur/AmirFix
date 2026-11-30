using AmirFix.Application.Abstractions.Persistence;
using AmirFix.Domain.Entities.Finance;
using MediatR;

namespace AmirFix.Application.Features.Incomes.Create;

public sealed class CreateIncomeHandler : IRequestHandler<CreateIncomeCommand, Guid>
{
    private readonly IIncomeRepository _incomes;
    private readonly IFinancialTransactionRepository _transactions;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IFinanceAccountRepository _accounts;
    private readonly IFinanceAccountTransactionRepository _accountTransactions;

    public CreateIncomeHandler(IIncomeRepository incomes, IFinancialTransactionRepository transactions, IUnitOfWork unitOfWork, IFinanceAccountRepository accounts, IFinanceAccountTransactionRepository accountTransactions)
    {
        _incomes = incomes;
        _transactions = transactions;
        _unitOfWork = unitOfWork;
        _accounts = accounts;
        _accountTransactions = accountTransactions;
    }

    public async Task<Guid> Handle(CreateIncomeCommand command, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(command.Title))
            throw new ArgumentException("عنوان درآمد الزامی است.", nameof(command.Title));
        if (command.Title.Trim().Length > 150)
            throw new ArgumentException("عنوان درآمد نمی‌تواند بیشتر از ۱۵۰ کاراکتر باشد.", nameof(command.Title));
        if (command.Amount <= 0)
            throw new ArgumentOutOfRangeException(nameof(command.Amount), "مبلغ درآمد باید بیشتر از صفر باشد.");

        var income = Income.Create(command.Title.Trim(), command.Amount, command.IncomeDate, command.Description?.Trim(), command.FinanceAccountId);
        await _incomes.AddAsync(income, cancellationToken);
        if (command.FinanceAccountId is Guid accountId)
        {
            var account = await _accounts.GetByIdAsync(accountId, cancellationToken) ?? throw new KeyNotFoundException("حساب مالی یافت نشد.");
            if (!account.IsActive) throw new InvalidOperationException("حساب مالی غیرفعال است.");
            account.RegisterInflow(command.Amount);
            _accounts.Update(account);
            await _accountTransactions.AddAsync(FinanceAccountTransaction.Create(account.Id, command.Amount, command.IncomeDate,
                FinanceAccountTransactionType.Income, income.Id, command.Description), cancellationToken);
        }
        await _transactions.AddAsync(
            FinancialTransaction.Create(command.Amount, command.IncomeDate, FinancialTransactionType.Income, "Income", income.Id, command.Description?.Trim()),
            cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return income.Id;
    }
}