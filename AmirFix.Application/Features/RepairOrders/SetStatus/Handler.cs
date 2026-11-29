using AmirFix.Application.Abstractions.Persistence;
using MediatR;
namespace AmirFix.Application.Features.RepairOrders.SetStatus;

public sealed class SetRepairOrderStatusHandler : IRequestHandler<SetRepairOrderStatusCommand> { private readonly IRepairOrderRepository _r; private readonly IUnitOfWork _u; public SetRepairOrderStatusHandler(IRepairOrderRepository r, IUnitOfWork u) { _r = r; _u = u; } public async Task Handle(SetRepairOrderStatusCommand x, CancellationToken ct) { var e = await _r.GetByIdAsync(x.Id, ct) ?? throw new KeyNotFoundException("Repair order not found."); e.SetStatus(x.Status); _r.Update(e); await _u.SaveChangesAsync(ct); } }
