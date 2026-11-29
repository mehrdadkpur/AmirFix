using MediatR;
using AmirFix.Application.Features.Customers.Common;
namespace AmirFix.Application.Features.Customers.GetAll;

public sealed record GetAllCustomersQuery() : IRequest<IReadOnlyList<CustomerDto>>;