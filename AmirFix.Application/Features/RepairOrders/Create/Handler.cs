using AmirFix.Application.Abstractions.Persistence;
using AmirFix.Domain.Entities.Repair;
using MediatR;
namespace AmirFix.Application.Features.RepairOrders.Create;

public sealed class CreateRepairOrderHandler : IRequestHandler<CreateRepairOrderCommand, Guid> { private readonly IRepairOrderRepository _r; private readonly IUnitOfWork _u; public CreateRepairOrderHandler(IRepairOrderRepository r, IUnitOfWork u) { _r = r; _u = u; } public async Task<Guid> Handle(CreateRepairOrderCommand x, CancellationToken ct) { var e = RepairOrder.Create(x.CustomerId, x.OrderNumber, x.ReceivedAt, x.Notes); await _r.AddAsync(e, ct); await _u.SaveChangesAsync(ct); return e.Id; } }
