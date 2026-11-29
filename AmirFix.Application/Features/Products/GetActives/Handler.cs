using AmirFix.Application.Abstractions.Persistence;
using AmirFix.Application.Features.Products.Common;
using MediatR;

namespace AmirFix.Application.Features.Products.GetActives
{
    public sealed class GetActiveProductsHandler : IRequestHandler<GetActiveProductsQuery, IReadOnlyList< ProductDto>>
    {
        private readonly IProductRepository _repository;

        public GetActiveProductsHandler(IProductRepository productRepository)
        {
            _repository = productRepository;
        }

        public async Task<IReadOnlyList< ProductDto>> Handle (GetActiveProductsQuery request , CancellationToken cancellationToken)
        {
            var products = await _repository.GetActiveProductsAsync (cancellationToken);

            return products.Select(x => x.ToDto()).ToList();
        }
    }
}
