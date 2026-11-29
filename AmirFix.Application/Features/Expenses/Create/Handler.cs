using AmirFix.Application.Abstractions.Persistence;
using AmirFix.Domain.Entities.Finance;
using MediatR;

namespace AmirFix.Application.Features.Expenses.Create;

public sealed class CreateExpenseHandler : IRequestHandler<CreateExpenseCommand, Guid>
{
    private readonly IExpenseRepository _expenses;
    private readonly IFinancialTransactionRepository _transactions;
    private readonly IUnitOfWork _unitOfWork;

    public CreateExpenseHandler(IExpenseRepository expenses, IFinancialTransactionRepository transactions, IUnitOfWork unitOfWork)
    {
        _expenses = expenses;
        _transactions = transactions;
        _unitOfWork = unitOfWork;
    }

    public async Task<Guid> Handle(CreateExpenseCommand command, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(command.Title))
            throw new ArgumentException("عنوان هزینه الزامی است.", nameof(command.Title));
        if (command.Title.Trim().Length > 150)
            throw new ArgumentException("عنوان هزینه نمی‌تواند بیشتر از ۱۵۰ کاراکتر باشد.", nameof(command.Title));
        if (command.Amount <= 0)
            throw new ArgumentOutOfRangeException(nameof(command.Amount), "مبلغ هزینه باید بیشتر از صفر باشد.");

        var expense = Expense.Create(command.Title.Trim(), command.Amount, command.ExpenseDate, command.Description?.Trim());
        await _expenses.AddAsync(expense, cancellationToken);
        await _transactions.AddAsync(
            FinancialTransaction.Create(command.Amount, command.ExpenseDate, FinancialTransactionType.Expense, "Expense", expense.Id, command.Description?.Trim()),
            cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return expense.Id;
    }
}