using AmirFix.Application.Abstractions.Persistence;
using MediatR;
namespace AmirFix.Application.Features.RepairOrders.GetDetails;

public sealed class GetRepairOrderDetailsHandler : IRequestHandler<GetRepairOrderDetailsQuery, RepairOrderDetailsDto>
{
    private readonly IRepairOrderRepository _orders; private readonly IRepairDeviceRepository _devices; private readonly IRepairDiagnosisRepository _diagnoses; private readonly IRepairPartRepository _parts; private readonly IRepairServiceRepository _services;
    public GetRepairOrderDetailsHandler(IRepairOrderRepository orders, IRepairDeviceRepository devices, IRepairDiagnosisRepository diagnoses, IRepairPartRepository parts, IRepairServiceRepository services) { _orders = orders; _devices = devices; _diagnoses = diagnoses; _parts = parts; _services = services; }
    public async Task<RepairOrderDetailsDto> Handle(GetRepairOrderDetailsQuery x, CancellationToken ct)
    {
        if (await _orders.GetByIdAsync(x.RepairOrderId, ct) is null) throw new KeyNotFoundException("Repair order not found.");
        var devices = (await _devices.GetAllAsync(ct)).Where(e => e.RepairOrderId == x.RepairOrderId).Select(e => e.Id).ToList();
        var diagnoses = (await _diagnoses.GetAllAsync(ct)).Where(e => e.RepairOrderId == x.RepairOrderId).Select(e => e.Id).ToList();
        var parts = (await _parts.GetAllAsync(ct)).Where(e => e.RepairOrderId == x.RepairOrderId).Select(e => e.Id).ToList();
        var services = (await _services.GetAllAsync(ct)).Where(e => e.RepairOrderId == x.RepairOrderId).Select(e => e.Id).ToList();
        return new(x.RepairOrderId, devices, diagnoses, parts, services);
    }
}