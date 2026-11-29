using MediatR;
namespace AmirFix.Application.Features.RepairOrders.Create;

public sealed record CreateRepairOrderCommand(Guid CustomerId, string OrderNumber, DateTime ReceivedAt, string? Notes) : IRequest<Guid>;
