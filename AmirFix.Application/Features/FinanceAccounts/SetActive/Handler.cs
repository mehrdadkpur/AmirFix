using AmirFix.Application.Abstractions.Persistence;
using MediatR;
namespace AmirFix.Application.Features.FinanceAccounts.SetActive;
public sealed class SetFinanceAccountActiveHandler : IRequestHandler<SetFinanceAccountActiveCommand, bool>
{
    private readonly IFinanceAccountRepository _accounts;
    private readonly IUnitOfWork _unitOfWork;
    public SetFinanceAccountActiveHandler(IFinanceAccountRepository accounts, IUnitOfWork unitOfWork) { _accounts = accounts; _unitOfWork = unitOfWork; }
    public async Task<bool> Handle(SetFinanceAccountActiveCommand request, CancellationToken ct)
    {
        var account = await _accounts.GetByIdAsync(request.Id, ct) ?? throw new KeyNotFoundException("حساب یافت نشد.");
        if (request.IsActive) account.Activate(); else account.Deactivate();
        _accounts.Update(account);
        await _unitOfWork.SaveChangesAsync(ct);
        return account.IsActive;
    }
}
