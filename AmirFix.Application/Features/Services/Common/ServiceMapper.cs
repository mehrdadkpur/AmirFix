
using AmirFix.Domain.Entities.Catalog;
namespace AmirFix.Application.Features.Services.Common;

public static class ServiceMapper
{
    public static ServiceDto ToDto(this Service entity) 
    { 
        return new ServiceDto(entity.Id, entity.Name, entity.IsActive); 
    }
}