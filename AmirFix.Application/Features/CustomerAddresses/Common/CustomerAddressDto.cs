namespace AmirFix.Application.Features.CustomerAddresses.Common;

public sealed record CustomerAddressDto(
    Guid Id,
    Guid CustomerId,
    string Title,
    string Address,
    string? PostalCode,
    bool IsDefault
    );