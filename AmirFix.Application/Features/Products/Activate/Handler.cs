using AmirFix.Application.Abstractions.Persistence;
using AmirFix.Application.Common.Exceptions;
using AmirFix.Application.Features.Products.Common;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace AmirFix.Application.Features.Products.Activate
{
    public sealed class ActivateProductHandler : IRequestHandler<ActivateProductCommand , ProductDto>
    {
        private readonly IProductRepository _repository;
        private readonly IUnitOfWork _unitOfWork;

        public ActivateProductHandler(IProductRepository repository, IUnitOfWork unitOfWork)
        {
            _repository = repository;
            _unitOfWork = unitOfWork;
        }

        public async Task<ProductDto> Handle(ActivateProductCommand request , CancellationToken cancellationToken)
        {
            var product = await _repository.GetByIdAsync(request.Id , cancellationToken);

            if (product == null)
            {
                throw new ProductNotFoundException(request.Id);
            }

            product.Activate();

            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return product.ToDto();
        }
    }
}
