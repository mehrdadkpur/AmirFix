using AmirFix.Application.Features.Warehouses.Common;
using MediatR;
namespace AmirFix.Application.Features.Warehouses.Deactivate;

public sealed record DeactivateWarehouseCommand(Guid Id) : IRequest<WarehouseDto>;