using MediatR;
namespace AmirFix.Application.Features.RepairOrders.RemovePart;

public sealed record RemoveRepairPartCommand(Guid Id) : IRequest;
