using AmirFix.Application.Features.Suppliers.Common;
using MediatR;
namespace AmirFix.Application.Features.Suppliers.Create;

public sealed record CreateSupplierCommand(
    string Name,
    string? Description) : IRequest<SupplierDto>;