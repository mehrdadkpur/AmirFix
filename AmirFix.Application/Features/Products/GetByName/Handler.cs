
using AmirFix.Application.Abstractions.Persistence;
using AmirFix.Application.Common.Exceptions;
using AmirFix.Application.Features.Products.Common;
using MediatR;

namespace AmirFix.Application.Features.Products.GetByName
{
    public sealed class GetProductByNameHandler : IRequestHandler<GetProductByNameQuery , ProductDto>
    {
        private readonly IProductRepository _repository;

        public GetProductByNameHandler(IProductRepository repository)
        {
            _repository = repository; 
        }

        public async Task<ProductDto> Handle(GetProductByNameQuery request , CancellationToken cancellationToken)
        {
            var product = await _repository.GetByNameAsync(request.name , cancellationToken);

            if (product == null)
            {
                throw new Exception("Product Name Not Found");
            }

            return product.ToDto();
        }
    }
}
