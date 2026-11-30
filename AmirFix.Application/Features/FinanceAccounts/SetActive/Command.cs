using MediatR;
namespace AmirFix.Application.Features.FinanceAccounts.SetActive;
public sealed record SetFinanceAccountActiveCommand(Guid Id, bool IsActive) : IRequest<bool>;
