
namespace AmirFix.Application.Common.Exceptions;

public sealed class InsufficientStockException : Exception
{
    public Guid WarehouseId { get; }
    public Guid ProductId { get; }
    public decimal AvailableQuantity { get; }
    public decimal RequestedQuantity { get; }

    public InsufficientStockException(
        Guid warehouseId,
        Guid productId,
        decimal availableQuantity,
        decimal requestedQuantity)
        : base("Insufficient stock for the requested operation.")
    {
        WarehouseId = warehouseId;
        ProductId = productId;
        AvailableQuantity = availableQuantity;
        RequestedQuantity = requestedQuantity;
    }
}
