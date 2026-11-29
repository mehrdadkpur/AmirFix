using MediatR;
using AmirFix.Domain.Entities.Inventory;
namespace AmirFix.Application.Features.Stocks.GetAll;

public sealed record GetAllStocksQuery() : IRequest<IReadOnlyList<Stock>>;