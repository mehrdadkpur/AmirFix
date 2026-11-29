using MediatR;
using AmirFix.Application.Features.Warehouses.Common;
namespace AmirFix.Application.Features.Warehouses.GetById;

public sealed record GetWarehouseByIdQuery(Guid Id) : IRequest<WarehouseDto?>;