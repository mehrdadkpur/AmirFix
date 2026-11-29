namespace AmirFix.Application.Common.Exceptions;

public sealed class DuplicateProductBarcodeException : Exception
{
    public DuplicateProductBarcodeException(string barcode)
        : base($"The Product Barcode '{barcode}' already exists.")
    {
    }
}