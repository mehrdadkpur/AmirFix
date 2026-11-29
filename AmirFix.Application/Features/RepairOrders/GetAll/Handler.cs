using AmirFix.Application.Abstractions.Persistence;
using AmirFix.Domain.Entities.Repair;
using MediatR;
namespace AmirFix.Application.Features.RepairOrders.GetAll;

public sealed class GetAllRepairOrdersHandler : IRequestHandler<GetAllRepairOrdersQuery, IReadOnlyList<RepairOrder>>
{
    private readonly IRepairOrderRepository _repository;
    public GetAllRepairOrdersHandler(IRepairOrderRepository repository) => _repository = repository;
    public Task<IReadOnlyList<RepairOrder>> Handle(GetAllRepairOrdersQuery request, CancellationToken ct) => _repository.GetAllAsync(ct);
}