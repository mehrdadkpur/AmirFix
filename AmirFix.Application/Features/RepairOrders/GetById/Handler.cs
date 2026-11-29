using AmirFix.Application.Abstractions.Persistence;
using AmirFix.Domain.Entities.Repair;
using MediatR;
namespace AmirFix.Application.Features.RepairOrders.GetById;

public sealed class GetRepairOrderByIdHandler : IRequestHandler<GetRepairOrderByIdQuery, RepairOrder?>
{
    private readonly IRepairOrderRepository _repository;
    public GetRepairOrderByIdHandler(IRepairOrderRepository repository) => _repository = repository;
    public Task<RepairOrder?> Handle(GetRepairOrderByIdQuery request, CancellationToken ct) => _repository.GetByIdAsync(request.Id, ct);
}