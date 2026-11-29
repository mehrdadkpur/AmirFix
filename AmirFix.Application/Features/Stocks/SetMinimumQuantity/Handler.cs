using AmirFix.Application.Abstractions.Persistence;
using AmirFix.Application.Common.Interfaces.Repositories;
using MediatR;

namespace AmirFix.Application.Features.Stocks.SetMinimumQuantity;

public sealed class SetStockMinimumQuantityHandler
    : IRequestHandler<SetStockMinimumQuantityCommand>
{
    private readonly IStockRepository _stocks;
    private readonly IUnitOfWork _unitOfWork;

    public SetStockMinimumQuantityHandler(
        IStockRepository stocks,
        IUnitOfWork unitOfWork)
    {
        _stocks = stocks;
        _unitOfWork = unitOfWork;
    }

    public async Task Handle(
        SetStockMinimumQuantityCommand request,
        CancellationToken cancellationToken)
    {
        if (request.MinimumQuantity < 0)
            throw new ArgumentOutOfRangeException(nameof(request.MinimumQuantity));

        var stock = await _stocks.GetByIdAsync(request.Id, cancellationToken)
            ?? throw new KeyNotFoundException("Stock not found.");

        stock.SetMinimumQuantity(request.MinimumQuantity);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }
}