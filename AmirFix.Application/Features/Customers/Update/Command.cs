using AmirFix.Application.Features.Customers.Common;
using MediatR;
namespace AmirFix.Application.Features.Customers.Update;

public sealed record UpdateCustomerCommand(Guid Id,
    string FirstName,
    string LastName,
    string? NationalCode,
    string? MobileNumber,
    string? HomePhoneNumber,
    string? Email,
    string? Notes) : IRequest<CustomerDto>;