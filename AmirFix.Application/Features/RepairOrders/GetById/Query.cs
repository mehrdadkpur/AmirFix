using MediatR;
using AmirFix.Domain.Entities.Repair;
namespace AmirFix.Application.Features.RepairOrders.GetById;

public sealed record GetRepairOrderByIdQuery(Guid Id) : IRequest<RepairOrder?>;
