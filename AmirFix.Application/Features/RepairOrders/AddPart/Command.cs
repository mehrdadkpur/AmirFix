using MediatR;
namespace AmirFix.Application.Features.RepairOrders.AddPart;

public sealed record AddRepairPartCommand(Guid RepairOrderId, Guid ProductId, decimal Quantity, decimal UnitPrice) : IRequest<Guid>;
