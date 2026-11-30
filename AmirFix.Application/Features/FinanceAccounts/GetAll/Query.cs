using AmirFix.Application.Features.FinanceAccounts.Common;
using MediatR;
namespace AmirFix.Application.Features.FinanceAccounts.GetAll;
public sealed record GetAllFinanceAccountsQuery : IRequest<IReadOnlyList<FinanceAccountDto>>;
