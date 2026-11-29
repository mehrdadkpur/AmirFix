
using AmirFix.Application.Features.Products.Common;
using MediatR;

namespace AmirFix.Application.Features.Products.GetByBarcode
{
    public sealed record GetProductByBarcodeQuery(string barcode): IRequest<ProductDto>;
}
