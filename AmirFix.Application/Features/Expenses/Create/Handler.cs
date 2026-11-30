using AmirFix.Application.Abstractions.Persistence;
using AmirFix.Domain.Entities.Finance;
using MediatR;

namespace AmirFix.Application.Features.Expenses.Create;

public sealed class CreateExpenseHandler : IRequestHandler<CreateExpenseCommand, Guid>
{
    private readonly IExpenseRepository _expenses;
    private readonly IFinancialTransactionRepository _transactions;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IFinanceAccountRepository _accounts;
    private readonly IFinanceAccountTransactionRepository _accountTransactions;

    public CreateExpenseHandler(IExpenseRepository expenses, IFinancialTransactionRepository transactions, IUnitOfWork unitOfWork, IFinanceAccountRepository accounts, IFinanceAccountTransactionRepository accountTransactions)
    {
        _expenses = expenses;
        _transactions = transactions;
        _unitOfWork = unitOfWork;
        _accounts = accounts;
        _accountTransactions = accountTransactions;
    }

    public async Task<Guid> Handle(CreateExpenseCommand command, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(command.Title))
            throw new ArgumentException("عنوان هزینه الزامی است.", nameof(command.Title));
        if (command.Title.Trim().Length > 150)
            throw new ArgumentException("عنوان هزینه نمی‌تواند بیشتر از ۱۵۰ کاراکتر باشد.", nameof(command.Title));
        if (command.Amount <= 0)
            throw new ArgumentOutOfRangeException(nameof(command.Amount), "مبلغ هزینه باید بیشتر از صفر باشد.");

        var expense = Expense.Create(command.Title.Trim(), command.Amount, command.ExpenseDate, command.Description?.Trim(), command.FinanceAccountId);
        await _expenses.AddAsync(expense, cancellationToken);
        if (command.FinanceAccountId is Guid accountId)
        {
            var account = await _accounts.GetByIdAsync(accountId, cancellationToken) ?? throw new KeyNotFoundException("حساب مالی یافت نشد.");
            if (!account.IsActive) throw new InvalidOperationException("حساب مالی غیرفعال است.");
            account.RegisterOutflow(command.Amount);
            _accounts.Update(account);
            await _accountTransactions.AddAsync(FinanceAccountTransaction.Create(account.Id, -command.Amount, command.ExpenseDate,
                FinanceAccountTransactionType.Expense, expense.Id, command.Description), cancellationToken);
        }
        await _transactions.AddAsync(
            FinancialTransaction.Create(command.Amount, command.ExpenseDate, FinancialTransactionType.Expense, "Expense", expense.Id, command.Description?.Trim()),
            cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return expense.Id;
    }
}