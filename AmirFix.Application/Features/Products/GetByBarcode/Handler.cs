using AmirFix.Application.Abstractions.Persistence;
using AmirFix.Application.Features.Products.Common;
using MediatR;

namespace AmirFix.Application.Features.Products.GetByBarcode
{
    public sealed class GetProductByBarcodeHandler : IRequestHandler<GetProductByBarcodeQuery , ProductDto>
    {
        private readonly IProductRepository _repository;

        public GetProductByBarcodeHandler(IProductRepository repository)
        {
            _repository = repository; 
        }

        public async Task<ProductDto> Handle(GetProductByBarcodeQuery request , CancellationToken cancellationToken)
        {
            var product = await _repository.GetByNameAsync(request.barcode , cancellationToken);

            if (product == null)
            {
                throw new Exception("Product BarCode Not Found");
            }

            return product.ToDto();
        }
    }
}
