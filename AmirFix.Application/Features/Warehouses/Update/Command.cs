using AmirFix.Application.Features.Warehouses.Common;
using MediatR;
namespace AmirFix.Application.Features.Warehouses.Update;

public sealed record UpdateWarehouseCommand(Guid Id,
    string Name,
    string? Description) : IRequest<WarehouseDto>;