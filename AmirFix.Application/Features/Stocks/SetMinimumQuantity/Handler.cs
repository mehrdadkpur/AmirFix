using AmirFix.Application.Abstractions.Persistence;
using AmirFix.Application.Common.Interfaces.Repositories;
using MediatR;

namespace AmirFix.Application.Features.Stocks.SetMinimumQuantity;

public sealed class SetStockMinimumQuantityHandler
    : IRequestHandler<SetStockMinimumQuantityCommand>
{
    private readonly IStockRepository _repository;
    private readonly IUnitOfWork _unitOfWork;

    public SetStockMinimumQuantityHandler(
        IStockRepository repository,
        IUnitOfWork unitOfWork)
    {
        _repository = repository;
        _unitOfWork = unitOfWork;
    }

    public async Task Handle(
        SetStockMinimumQuantityCommand request,
        CancellationToken cancellationToken)
    {
        var stock = await _repository.GetByIdAsync(request.Id, cancellationToken)
            ?? throw new KeyNotFoundException("Stock not found.");

        stock.SetMinimumQuantity(request.MinimumQuantity);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }
}