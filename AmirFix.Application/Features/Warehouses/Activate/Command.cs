using AmirFix.Application.Features.Warehouses.Common;
using MediatR;
namespace AmirFix.Application.Features.Warehouses.Activate;

public sealed record ActivateWarehouseCommand(Guid Id) : IRequest<WarehouseDto>;