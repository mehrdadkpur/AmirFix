using AmirFix.Application.Features.Customers.Common;
using MediatR;
namespace AmirFix.Application.Features.Customers.Deactivate;

public sealed record DeactivateCustomerCommand(Guid Id) : IRequest<CustomerDto>;