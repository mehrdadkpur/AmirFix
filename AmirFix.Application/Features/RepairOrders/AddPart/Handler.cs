using AmirFix.Application.Abstractions.Persistence;
using AmirFix.Domain.Entities.Repair;
using MediatR;
namespace AmirFix.Application.Features.RepairOrders.AddPart;

public sealed class AddRepairPartHandler : IRequestHandler<AddRepairPartCommand, Guid> { private readonly IRepairOrderRepository _orders; private readonly IRepairPartRepository _r; private readonly IUnitOfWork _u; public AddRepairPartHandler(IRepairOrderRepository orders, IRepairPartRepository r, IUnitOfWork u) { _orders = orders; _r = r; _u = u; } public async Task<Guid> Handle(AddRepairPartCommand x, CancellationToken ct) { if (await _orders.GetByIdAsync(x.RepairOrderId, ct) is null) throw new KeyNotFoundException("Repair order not found."); if (x.Quantity <= 0 || x.UnitPrice < 0) throw new ArgumentOutOfRangeException(); var e = RepairPart.Create(x.RepairOrderId, x.ProductId, x.Quantity, x.UnitPrice); await _r.AddAsync(e, ct); await _u.SaveChangesAsync(ct); return e.Id; } }
