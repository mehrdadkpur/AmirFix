
using AmirFix.Domain.Entities.Finance;
namespace AmirFix.Application.Features.PaymentMethods.Common;

public static class PaymentMethodMapper
{
    public static PaymentMethodDto ToResponse(this PaymentMethod entity) => new(entity.Id, entity.Name, entity.IsActive);
}