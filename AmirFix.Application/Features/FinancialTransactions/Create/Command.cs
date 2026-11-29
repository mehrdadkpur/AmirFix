using AmirFix.Domain.Entities.Finance;
using MediatR;
namespace AmirFix.Application.Features.FinancialTransactions.Create;

public sealed record CreateFinancialTransactionCommand(
    decimal Amount, 
    DateTime Date, 
    FinancialTransactionType Type, 
    string? ReferenceType = null, 
    Guid? ReferenceId = null, 
    string? Description = null) : IRequest<Guid>;
