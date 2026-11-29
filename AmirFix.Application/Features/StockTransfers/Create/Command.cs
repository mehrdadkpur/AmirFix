using MediatR;

namespace AmirFix.Application.Features.StockTransfers.Create;

public sealed record CreateStockTransferCommand(
    Guid SourceWarehouseId,
    Guid DestinationWarehouseId,
    Guid ProductId,
    decimal Quantity,
    string? Description = null) : IRequest<Guid>;