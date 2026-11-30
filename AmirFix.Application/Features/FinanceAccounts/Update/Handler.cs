using AmirFix.Application.Abstractions.Persistence;
using AmirFix.Application.Features.FinanceAccounts.Common;
using MediatR;
namespace AmirFix.Application.Features.FinanceAccounts.Update;
public sealed class UpdateFinanceAccountHandler : IRequestHandler<UpdateFinanceAccountCommand, FinanceAccountDto>
{
    private readonly IFinanceAccountRepository _accounts;
    private readonly IUnitOfWork _unitOfWork;
    public UpdateFinanceAccountHandler(IFinanceAccountRepository accounts, IUnitOfWork unitOfWork) { _accounts = accounts; _unitOfWork = unitOfWork; }
    public async Task<FinanceAccountDto> Handle(UpdateFinanceAccountCommand request, CancellationToken ct)
    {
        var account = await _accounts.GetByIdAsync(request.Id, ct) ?? throw new KeyNotFoundException("حساب یافت نشد.");
        account.Update(request.Name, request.Type, request.BankName, request.AccountNumber, request.Iban);
        _accounts.Update(account);
        await _unitOfWork.SaveChangesAsync(ct);
        return FinanceAccountDto.From(account);
    }
}
