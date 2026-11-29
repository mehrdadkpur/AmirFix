using MediatR;
namespace AmirFix.Application.Features.RepairOrders.Complete;

public sealed record CompleteRepairOrderCommand(Guid Id, Guid WarehouseId) : IRequest;
