using AmirFix.Domain.Entities.Repair;
using MediatR;
namespace AmirFix.Application.Features.RepairOrders.SetStatus;

public sealed record SetRepairOrderStatusCommand(Guid Id, RepairOrderStatus Status) : IRequest;
