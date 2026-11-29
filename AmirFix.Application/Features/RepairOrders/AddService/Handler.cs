using AmirFix.Application.Abstractions.Persistence;
using AmirFix.Domain.Entities.Repair;
using MediatR;
namespace AmirFix.Application.Features.RepairOrders.AddService;

public sealed class AddRepairServiceHandler : IRequestHandler<AddRepairServiceCommand, Guid> { private readonly IRepairOrderRepository _orders; private readonly IRepairServiceRepository _r; private readonly IUnitOfWork _u; public AddRepairServiceHandler(IRepairOrderRepository orders, IRepairServiceRepository r, IUnitOfWork u) { _orders = orders; _r = r; _u = u; } public async Task<Guid> Handle(AddRepairServiceCommand x, CancellationToken ct) { if (await _orders.GetByIdAsync(x.RepairOrderId, ct) is null) throw new KeyNotFoundException("Repair order not found."); if (x.Quantity <= 0 || x.UnitPrice < 0) throw new ArgumentOutOfRangeException(); var e = RepairService.Create(x.RepairOrderId, x.ServiceId, x.Quantity, x.UnitPrice); await _r.AddAsync(e, ct); await _u.SaveChangesAsync(ct); return e.Id; } }
