using MediatR;
using AmirFix.Application.Features.Warehouses.Common;
namespace AmirFix.Application.Features.Warehouses.GetAll;

public sealed record GetAllWarehousesQuery() : IRequest<IReadOnlyList<WarehouseDto>>;