using AmirFix.Application.Features.Customers.Common;
using MediatR;
namespace AmirFix.Application.Features.Customers.Create;

public sealed record CreateCustomerCommand(
    string FirstName,
    string LastName,
    string? NationalCode,
    string? MobileNumber,
    string? HomePhoneNumber,
    string? Email,
    string? Notes) : IRequest<CustomerDto>;