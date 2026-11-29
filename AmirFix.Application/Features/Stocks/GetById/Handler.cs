using AmirFix.Application.Abstractions.Persistence;
using AmirFix.Application.Common.Interfaces.Repositories;
using AmirFix.Domain.Entities.Inventory;
using MediatR;
namespace AmirFix.Application.Features.Stocks.GetById;

public sealed class GetStockByIdHandler : IRequestHandler<GetStockByIdQuery, Stock?> { private readonly IStockRepository _r; public GetStockByIdHandler(IStockRepository r) => _r = r; public Task<Stock?> Handle(GetStockByIdQuery x, CancellationToken ct) => _r.GetByIdAsync(x.Id, ct); }
