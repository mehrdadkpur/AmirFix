using AmirFix.Application.Features.Suppliers.Common;
using MediatR;
namespace AmirFix.Application.Features.Suppliers.Activate;

public sealed record ActivateSupplierCommand(Guid Id) : IRequest<SupplierDto>;