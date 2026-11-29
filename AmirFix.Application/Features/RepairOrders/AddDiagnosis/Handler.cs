using AmirFix.Application.Abstractions.Persistence;
using AmirFix.Domain.Entities.Repair;
using MediatR;
namespace AmirFix.Application.Features.RepairOrders.AddDiagnosis;

public sealed class AddRepairDiagnosisHandler : IRequestHandler<AddRepairDiagnosisCommand, Guid> { private readonly IRepairOrderRepository _orders; private readonly IRepairDiagnosisRepository _r; private readonly IUnitOfWork _u; public AddRepairDiagnosisHandler(IRepairOrderRepository orders, IRepairDiagnosisRepository r, IUnitOfWork u) { _orders = orders; _r = r; _u = u; } public async Task<Guid> Handle(AddRepairDiagnosisCommand x, CancellationToken ct) { if (await _orders.GetByIdAsync(x.RepairOrderId, ct) is null) throw new KeyNotFoundException("Repair order not found."); var e = RepairDiagnosis.Create(x.RepairOrderId, x.Description, x.TechnicianNotes, x.EstimatedLaborAmount); await _r.AddAsync(e, ct); await _u.SaveChangesAsync(ct); return e.Id; } }
