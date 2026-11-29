using AmirFix.Application.Abstractions.Persistence;
using MediatR;
namespace AmirFix.Application.Features.RepairOrders.ApproveDiagnosis;

public sealed class ApproveRepairDiagnosisHandler : IRequestHandler<ApproveRepairDiagnosisCommand> { private readonly IRepairDiagnosisRepository _r; private readonly IUnitOfWork _u; public ApproveRepairDiagnosisHandler(IRepairDiagnosisRepository r, IUnitOfWork u) { _r = r; _u = u; } public async Task Handle(ApproveRepairDiagnosisCommand x, CancellationToken ct) { var e = await _r.GetByIdAsync(x.Id, ct) ?? throw new KeyNotFoundException("Repair diagnosis not found."); e.Approve(); _r.Update(e); await _u.SaveChangesAsync(ct); } }
