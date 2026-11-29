using AmirFix.Application.Features.Warehouses.Common;
using MediatR;
namespace AmirFix.Application.Features.Warehouses.Create;

public sealed record CreateWarehouseCommand(
    string Name,
    string? Description) : IRequest<WarehouseDto>;