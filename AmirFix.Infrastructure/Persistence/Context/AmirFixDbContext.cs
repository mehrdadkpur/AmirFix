using AmirFix.Domain.Entities.Catalog;
using AmirFix.Domain.Entities.Catalog;
using AmirFix.Domain.Entities.Catalog;
using AmirFix.Domain.Entities.Catalog;
using AmirFix.Domain.Entities.Catalog;
using AmirFix.Domain.Entities.Customer;
using AmirFix.Domain.Entities.Customer;
using AmirFix.Domain.Entities.Customer;
using AmirFix.Domain.Entities.Finance;
using AmirFix.Domain.Entities.Finance;
using AmirFix.Domain.Entities.Finance;
using AmirFix.Domain.Entities.Finance;
using AmirFix.Domain.Entities.Finance;
using AmirFix.Domain.Entities.Finance;
using AmirFix.Domain.Entities.Finance;
using AmirFix.Domain.Entities.Identity;
using AmirFix.Domain.Entities.Identity;
using AmirFix.Domain.Entities.Identity;
using AmirFix.Domain.Entities.Identity;
using AmirFix.Domain.Entities.Identity;
using AmirFix.Domain.Entities.Identity;
using AmirFix.Domain.Entities.Identity;
using AmirFix.Domain.Entities.Identity;
using AmirFix.Domain.Entities.Inventory;
using AmirFix.Domain.Entities.Inventory;
using AmirFix.Domain.Entities.Inventory;
using AmirFix.Domain.Entities.Inventory;
using AmirFix.Domain.Entities.Purchase;
using AmirFix.Domain.Entities.Purchase;
using AmirFix.Domain.Entities.Repair;
using AmirFix.Domain.Entities.Repair;
using AmirFix.Domain.Entities.Repair;
using AmirFix.Domain.Entities.Repair;
using AmirFix.Domain.Entities.Repair;
using AmirFix.Domain.Entities.Sales;
using AmirFix.Domain.Entities.Sales;
using AmirFix.Domain.Entities.Supplier;
using Microsoft.EntityFrameworkCore;
using System.Data;
using System.Security;
namespace AmirFix.Infrastructure.Persistence;

public class AmirFixDbContext : DbContext
{
    public AmirFixDbContext(DbContextOptions<AmirFixDbContext> options) : base(options) { }
    public DbSet<User> Users => Set<User>();
    public DbSet<Role> Roles => Set<Role>();
    public DbSet<Permission> Permissions => Set<Permission>();
    public DbSet<UserRole> UserRoles => Set<UserRole>();
    public DbSet<RolePermission> RolePermissions => Set<RolePermission>();
    public DbSet<RefreshToken> RefreshTokens => Set<RefreshToken>();
    public DbSet<LoginHistory> LoginHistorys => Set<LoginHistory>();
    public DbSet<SecurityAudit> SecurityAudits => Set<SecurityAudit>();
    public DbSet<Customer> Customers => Set<Customer>();
    public DbSet<CustomerAddress> CustomerAddresss => Set<CustomerAddress>();
    public DbSet<ProductCategory> ProductCategories => Set<ProductCategory>();
    public DbSet<ProductBrand> ProductBrands => Set<ProductBrand>();
    public DbSet<ProductUnit> ProductUnits => Set<ProductUnit>();
    public DbSet<Product> Products => Set<Product>();
    public DbSet<Service> Services => Set<Service>();
    public DbSet<Supplier> Suppliers => Set<Supplier>();
    public DbSet<Warehouse> Warehouses => Set<Warehouse>();
    public DbSet<Stock> Stocks => Set<Stock>();
    public DbSet<InventoryTransaction> InventoryTransactions => Set<InventoryTransaction>();
    public DbSet<InventoryCostLayer> InventoryCostLayers => Set<InventoryCostLayer>();
    public DbSet<InventoryCostConsumption> InventoryCostConsumptions => Set<InventoryCostConsumption>();
    public DbSet<StockAdjustment> StockAdjustments => Set<StockAdjustment>();
    public DbSet<PurchaseInvoice> PurchaseInvoices => Set<PurchaseInvoice>();
    public DbSet<PurchaseInvoiceItem> PurchaseInvoiceItems => Set<PurchaseInvoiceItem>();
    public DbSet<SalesInvoice> SalesInvoices => Set<SalesInvoice>();
    public DbSet<SalesInvoiceItem> SalesInvoiceItems => Set<SalesInvoiceItem>();
    public DbSet<RepairOrder> RepairOrders => Set<RepairOrder>();
    public DbSet<RepairDevice> RepairDevices => Set<RepairDevice>();
    public DbSet<RepairDiagnosis> RepairDiagnosiss => Set<RepairDiagnosis>();
    public DbSet<RepairPart> RepairParts => Set<RepairPart>();
    public DbSet<RepairService> RepairServices => Set<RepairService>();
    public DbSet<Payment> Payments => Set<Payment>();
    public DbSet<PaymentMethod> PaymentMethods => Set<PaymentMethod>();
    public DbSet<Receivable> Receivables => Set<Receivable>();
    public DbSet<Payable> Payables => Set<Payable>();
    public DbSet<Expense> Expenses => Set<Expense>();
    public DbSet<Income> Incomes => Set<Income>();
    public DbSet<FinancialTransaction> FinancialTransactions => Set<FinancialTransaction>();
    public DbSet<FinanceAccount> FinanceAccounts => Set<FinanceAccount>();
    public DbSet<FinanceAccountTransaction> FinanceAccountTransactions => Set<FinanceAccountTransaction>();
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(AmirFixDbContext).Assembly);

        // Configure every decimal column explicitly to avoid SQL Server's
        // implicit decimal(18, 2) mapping and silent precision loss.
        foreach (var property in modelBuilder.Model.GetEntityTypes()
                     .SelectMany(entityType => entityType.GetProperties())
                     .Where(property =>
                         (Nullable.GetUnderlyingType(property.ClrType) ?? property.ClrType) == typeof(decimal)))
        {
            var isQuantity = property.Name.Contains("Quantity", StringComparison.OrdinalIgnoreCase);
            property.SetPrecision(18);
            property.SetScale(isQuantity ? 3 : 2);
        }
    }
}