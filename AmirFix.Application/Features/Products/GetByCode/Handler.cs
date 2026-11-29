
using AmirFix.Application.Abstractions.Persistence;
using AmirFix.Application.Common.Exceptions;
using AmirFix.Application.Features.Products.Common;
using MediatR;

namespace AmirFix.Application.Features.Products.GetByCode
{
    public sealed class GetProductByCodeHandler : IRequestHandler<GetProductByCodeQuery , ProductDto>
    {
        private readonly IProductRepository _repository;

        public GetProductByCodeHandler(IProductRepository repository)
        {
            _repository = repository; 
        }

        public async Task<ProductDto> Handle(GetProductByCodeQuery request , CancellationToken cancellationToken)
        {
            var product = await _repository.GetByNameAsync(request.code , cancellationToken);

            if (product == null)
            {
                throw new Exception("Product Code Not Found");
            }

            return product.ToDto();
        }
    }
}
