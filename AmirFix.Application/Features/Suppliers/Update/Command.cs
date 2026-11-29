
using AmirFix.Application.Features.Suppliers.Common;
using MediatR;
namespace AmirFix.Application.Features.Suppliers.Update;

public sealed record UpdateSupplierCommand(Guid Id,
    string Name,
    string? Description) : IRequest<SupplierDto>;