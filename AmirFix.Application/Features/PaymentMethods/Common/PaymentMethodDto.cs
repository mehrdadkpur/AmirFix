namespace AmirFix.Application.Features.PaymentMethods.Common;

public sealed record PaymentMethodDto(Guid Id, string DisplayName, bool IsActive);