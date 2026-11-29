using AmirFix.Application.Abstractions.Persistence;
using AmirFix.Application.Common.Interfaces.Repositories;
using MediatR;
namespace AmirFix.Application.Features.Stocks.SetMinimumQuantity;

public sealed class SetStockMinimumQuantityHandler : IRequestHandler<SetStockMinimumQuantityCommand> { private readonly IStockRepository _r; private readonly IUnitOfWork _u; public SetStockMinimumQuantityHandler(IStockRepository r, IUnitOfWork u) { _r = r; _u = u; } public async Task Handle(SetStockMinimumQuantityCommand x, CancellationToken ct) { if (x.MinimumQuantity < 0) throw new ArgumentOutOfRangeException(nameof(x.MinimumQuantity)); var e = await _r.GetByIdAsync(x.Id, ct) ?? throw new KeyNotFoundException("Stock not found."); await _u.SaveChangesAsync(ct); } }
