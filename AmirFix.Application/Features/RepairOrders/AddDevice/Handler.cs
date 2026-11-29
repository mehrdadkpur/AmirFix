using AmirFix.Application.Abstractions.Persistence;
using AmirFix.Domain.Entities.Repair;
using MediatR;
namespace AmirFix.Application.Features.RepairOrders.AddDevice;

public sealed class AddRepairDeviceHandler : IRequestHandler<AddRepairDeviceCommand, Guid> { private readonly IRepairOrderRepository _orders; private readonly IRepairDeviceRepository _r; private readonly IUnitOfWork _u; public AddRepairDeviceHandler(IRepairOrderRepository orders, IRepairDeviceRepository r, IUnitOfWork u) { _orders = orders; _r = r; _u = u; } public async Task<Guid> Handle(AddRepairDeviceCommand x, CancellationToken ct) { if (await _orders.GetByIdAsync(x.RepairOrderId, ct) is null) throw new KeyNotFoundException("Repair order not found."); var e = RepairDevice.Create(x.RepairOrderId, x.DeviceType, x.Brand, x.Model, x.SerialNumber, x.CustomerDescription, x.Accessories); await _r.AddAsync(e, ct); await _u.SaveChangesAsync(ct); return e.Id; } }
