using AmirFix.Domain.Entities.Supplier;
namespace AmirFix.Application.Features.Suppliers.Common;

public static class SupplierMapper
{
    public static SupplierDto ToDto(this Supplier supplier) 
    { 
        return new SupplierDto(supplier.Id, supplier.Name, supplier.IsActive); 
    }
}