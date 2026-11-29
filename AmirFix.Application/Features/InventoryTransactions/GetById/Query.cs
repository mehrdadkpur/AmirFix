using MediatR;
using AmirFix.Domain.Entities.Inventory;
namespace AmirFix.Application.Features.InventoryTransactions.GetById;

public sealed record GetInventoryTransactionByIdQuery(Guid Id) : IRequest<InventoryTransaction?>;
