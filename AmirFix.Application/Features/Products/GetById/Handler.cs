
using AmirFix.Application.Abstractions.Persistence;
using AmirFix.Application.Common.Exceptions;
using AmirFix.Application.Features.Products.Common;
using MediatR;

namespace AmirFix.Application.Features.Products.GetById
{
    public sealed class GetProductByIdHandler : IRequestHandler<GetProductByIdQuery , ProductDto>
    {
        private readonly IProductRepository _repository;

        public GetProductByIdHandler(IProductRepository repository)
        {
            _repository = repository; 
        }

        public async Task<ProductDto> Handle(GetProductByIdQuery request , CancellationToken cancellationToken)
        {
            var product = await _repository.GetByIdAsync(request.Id , cancellationToken);

            if (product == null)
            {
                throw new ProductNotFoundException(request.Id);
            }

            return product.ToDto();
        }
    }
}
