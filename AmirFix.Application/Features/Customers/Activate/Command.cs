using AmirFix.Application.Features.Customers.Common;
using MediatR;
namespace AmirFix.Application.Features.Customers.Activate;

public sealed record ActivateCustomerCommand(Guid Id) : IRequest<CustomerDto>;