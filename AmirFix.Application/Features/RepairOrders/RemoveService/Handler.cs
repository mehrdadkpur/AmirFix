using AmirFix.Application.Abstractions.Persistence;
using MediatR;
namespace AmirFix.Application.Features.RepairOrders.RemoveService;

public sealed class RemoveRepairServiceHandler : IRequestHandler<RemoveRepairServiceCommand> { private readonly IRepairServiceRepository _r; private readonly IUnitOfWork _u; public RemoveRepairServiceHandler(IRepairServiceRepository r, IUnitOfWork u) { _r = r; _u = u; } public async Task Handle(RemoveRepairServiceCommand x, CancellationToken ct) { var e = await _r.GetByIdAsync(x.Id, ct) ?? throw new KeyNotFoundException("Repair service not found."); _r.Remove(e); await _u.SaveChangesAsync(ct); } }
