using AmirFix.Application.Abstractions.Persistence;
using AmirFix.Application.Features.FinanceAccounts.Common;
using MediatR;
namespace AmirFix.Application.Features.FinanceAccounts.GetAll;
public sealed class GetAllFinanceAccountsHandler : IRequestHandler<GetAllFinanceAccountsQuery, IReadOnlyList<FinanceAccountDto>>
{
    private readonly IFinanceAccountRepository _accounts;
    public GetAllFinanceAccountsHandler(IFinanceAccountRepository accounts) => _accounts = accounts;
    public async Task<IReadOnlyList<FinanceAccountDto>> Handle(GetAllFinanceAccountsQuery request, CancellationToken ct)
        => (await _accounts.GetAllAsync(ct)).Select(FinanceAccountDto.From).ToList();
}
