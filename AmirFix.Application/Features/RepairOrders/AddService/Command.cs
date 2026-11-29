using MediatR;
namespace AmirFix.Application.Features.RepairOrders.AddService;

public sealed record AddRepairServiceCommand(Guid RepairOrderId, Guid ServiceId, decimal Quantity, decimal UnitPrice) : IRequest<Guid>;
