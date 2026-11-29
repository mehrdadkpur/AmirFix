using MediatR;
namespace AmirFix.Application.Features.StockAdjustments.CreateAndApply;

public sealed record CreateAndApplyStockAdjustmentCommand(Guid WarehouseId, Guid ProductId, decimal Quantity, bool IsIncrease, string? Reason) : IRequest<Guid>;
