using MediatR;
namespace AmirFix.Application.Features.RepairOrders.ApproveDiagnosis;

public sealed record ApproveRepairDiagnosisCommand(Guid Id) : IRequest;
