using MediatR;
using AmirFix.Domain.Entities.Inventory;
namespace AmirFix.Application.Features.InventoryTransactions.GetAll;

public sealed record GetAllInventoryTransactionsQuery() : IRequest<IReadOnlyList<InventoryTransaction>>;
