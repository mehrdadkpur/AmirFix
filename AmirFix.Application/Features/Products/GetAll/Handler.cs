using AmirFix.Application.Abstractions.Persistence;
using AmirFix.Application.Features.Products.Common;
using MediatR;

namespace AmirFix.Application.Features.Products.GetAll
{
    public sealed class GetAllProductsHandler : IRequestHandler<GetAllProductsQuery ,IReadOnlyList< ProductDto>>
    {
        private readonly IProductRepository _repository;

        public GetAllProductsHandler(IProductRepository productRepository)
        {
            _repository = productRepository;
        }

        public async Task<IReadOnlyList< ProductDto>> Handle (GetAllProductsQuery request , CancellationToken cancellationToken)
        {
            var products = await _repository.GetAllAsync (cancellationToken);

            return products.Select(x => x.ToDto()).ToList();
        }
    }
}
