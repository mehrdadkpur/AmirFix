using AmirFix.Application.Abstractions.Persistence;
using AmirFix.Application.Common.Exceptions;
using AmirFix.Application.Features.Products.Common;
using MediatR;

namespace AmirFix.Application.Features.Products.Deactivate
{
    public sealed class DeactivateProductHandler : IRequestHandler<DeactivateProductCommand , ProductDto>
    {
        private readonly IProductRepository _repository;
        private readonly IUnitOfWork _unitOfWork;

        public DeactivateProductHandler(IProductRepository repository, IUnitOfWork unitOfWork)
        {
            _repository = repository;
            _unitOfWork = unitOfWork;
        }

        public async Task<ProductDto> Handle(DeactivateProductCommand request , CancellationToken cancellationToken)
        {
            var product = await _repository.GetByIdAsync(request.Id , cancellationToken);

            if (product == null)
            {
                throw new ProductNotFoundException(request.Id);
            }

            product.Deactivate();

            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return product.ToDto();
        }
    }
}
