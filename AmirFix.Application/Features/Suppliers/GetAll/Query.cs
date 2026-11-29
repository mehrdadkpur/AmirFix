using MediatR;
using AmirFix.Application.Features.Suppliers.Common;
namespace AmirFix.Application.Features.Suppliers.GetAll;

public sealed record GetAllSuppliersQuery() : IRequest<IReadOnlyList<SupplierDto>>;