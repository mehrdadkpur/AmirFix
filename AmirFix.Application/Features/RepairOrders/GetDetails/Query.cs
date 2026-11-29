using MediatR;
namespace AmirFix.Application.Features.RepairOrders.GetDetails;

public sealed record GetRepairOrderDetailsQuery(Guid RepairOrderId) : IRequest<RepairOrderDetailsDto>;
public sealed record RepairOrderDetailsDto(Guid RepairOrderId, IReadOnlyList<Guid> DeviceIds, IReadOnlyList<Guid> DiagnosisIds, IReadOnlyList<Guid> PartIds, IReadOnlyList<Guid> ServiceIds);
