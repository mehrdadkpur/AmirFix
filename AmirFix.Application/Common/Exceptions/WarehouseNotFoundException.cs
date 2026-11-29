namespace AmirFix.Application.Common.Exceptions;

public sealed class WarehouseNotFoundException : Exception
{
    public WarehouseNotFoundException(Guid Id)
        : base($"This Warehose {Id} Not Found")
    {
    }
}