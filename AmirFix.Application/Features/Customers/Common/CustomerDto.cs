namespace AmirFix.Application.Features.Customers.Common;

public sealed record CustomerDto(
    Guid Id,
    string FirstName,
    string LastName,
    string? NationalCode,
    string? MobileNumber,
    string? HomePhoneNumber,
    string? Email,
    string? Notes,
    bool IsActive
    );