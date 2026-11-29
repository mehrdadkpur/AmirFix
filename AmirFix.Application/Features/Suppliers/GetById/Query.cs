using MediatR;
using AmirFix.Application.Features.Suppliers.Common;
namespace AmirFix.Application.Features.Suppliers.GetById;

public sealed record GetSupplierByIdQuery(Guid Id) : IRequest<SupplierDto?>;