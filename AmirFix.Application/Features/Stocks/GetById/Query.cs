using MediatR;
using AmirFix.Domain.Entities.Inventory;
namespace AmirFix.Application.Features.Stocks.GetById;

public sealed record GetStockByIdQuery(Guid Id) : IRequest<Stock?>;
