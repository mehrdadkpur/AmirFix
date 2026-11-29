using AmirFix.Application.Abstractions.Persistence;
using AmirFix.Application.Common.Interfaces.Repositories;
using AmirFix.Domain.Entities.Inventory;
using MediatR;
namespace AmirFix.Application.Features.Stocks.GetAll;

public sealed class GetAllStocksHandler : IRequestHandler<GetAllStocksQuery, IReadOnlyList<Stock>> { private readonly IStockRepository _r; public GetAllStocksHandler(IStockRepository r) => _r = r; public Task<IReadOnlyList<Stock>> Handle(GetAllStocksQuery x, CancellationToken ct) => _r.GetAllAsync(ct); }
