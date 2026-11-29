using AmirFix.Application.Abstractions.Persistence;
using MediatR;
namespace AmirFix.Application.Features.RepairOrders.RemovePart;

public sealed class RemoveRepairPartHandler : IRequestHandler<RemoveRepairPartCommand> { private readonly IRepairPartRepository _r; private readonly IUnitOfWork _u; public RemoveRepairPartHandler(IRepairPartRepository r, IUnitOfWork u) { _r = r; _u = u; } public async Task Handle(RemoveRepairPartCommand x, CancellationToken ct) { var e = await _r.GetByIdAsync(x.Id, ct) ?? throw new KeyNotFoundException("Repair part not found."); _r.Remove(e); await _u.SaveChangesAsync(ct); } }
