using MediatR;
namespace AmirFix.Application.Features.FinanceAccounts.Transfer;
public sealed record TransferFinanceAccountCommand(Guid FromAccountId, Guid ToAccountId, decimal Amount, DateTime TransferDate, string? Description) : IRequest<Guid>;
