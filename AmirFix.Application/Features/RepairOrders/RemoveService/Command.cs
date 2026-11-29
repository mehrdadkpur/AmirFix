using MediatR;
namespace AmirFix.Application.Features.RepairOrders.RemoveService;

public sealed record RemoveRepairServiceCommand(Guid Id) : IRequest;
