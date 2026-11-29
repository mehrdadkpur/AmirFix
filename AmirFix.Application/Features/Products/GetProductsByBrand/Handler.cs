using AmirFix.Application.Abstractions.Persistence;
using AmirFix.Application.Features.Products.Common;
using MediatR;

namespace AmirFix.Application.Features.Products.GetProductsByBrand
{
    public sealed class GetProductsByBrandHandler : IRequestHandler<GetProductsByBrandQuery ,IReadOnlyList< ProductDto>>
    {
        private readonly IProductRepository _repository;

        public GetProductsByBrandHandler(IProductRepository productRepository)
        {
            _repository = productRepository;
        }

        public async Task<IReadOnlyList< ProductDto>> Handle (GetProductsByBrandQuery request , CancellationToken cancellationToken)
        {
            var products = await _repository.GetProductsByBrandAsync (request.brandId,cancellationToken);

            return products.Select(x => x.ToDto()).ToList();
        }
    }
}
