using MediatR;
namespace AmirFix.Application.Features.RepairOrders.AddDevice;

public sealed record AddRepairDeviceCommand(Guid RepairOrderId, string DeviceType, string? Brand, string? Model, string? SerialNumber, string? CustomerDescription, string? Accessories) : IRequest<Guid>;
