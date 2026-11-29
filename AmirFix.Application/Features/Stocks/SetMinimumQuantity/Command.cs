using MediatR;
namespace AmirFix.Application.Features.Stocks.SetMinimumQuantity;

public sealed record SetStockMinimumQuantityCommand(Guid Id, decimal MinimumQuantity) : IRequest;
