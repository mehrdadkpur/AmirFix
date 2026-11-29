using MediatR;
using AmirFix.Domain.Entities.Repair;
namespace AmirFix.Application.Features.RepairOrders.GetAll;

public sealed record GetAllRepairOrdersQuery() : IRequest<IReadOnlyList<RepairOrder>>;
