using AmirFix.Application.Features.Suppliers.Common;
using MediatR;
namespace AmirFix.Application.Features.Suppliers.Deactivate;

public sealed record DeactivateSupplierCommand(Guid Id) : IRequest<SupplierDto>;
