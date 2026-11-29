using MediatR;
using AmirFix.Application.Features.Customers.Common;
namespace AmirFix.Application.Features.Customers.GetById;

public sealed record GetCustomerByIdQuery(Guid Id) : IRequest<CustomerDto>;