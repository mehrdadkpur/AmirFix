using MediatR;
namespace AmirFix.Application.Features.RepairOrders.AddDiagnosis;

public sealed record AddRepairDiagnosisCommand(Guid RepairOrderId, string Description, string? TechnicianNotes, decimal EstimatedLaborAmount) : IRequest<Guid>;
