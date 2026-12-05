using Dream.Application.Security;
using Dream.Domain.V1.Common;
using Dream.Domain.V1.Common.Interfaces;
using Dream.Domain.V1.Entites;
using Dream.EF.Configurations.Common;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using System.Reflection;

namespace Dream.EF.Context;

public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options,
    IDomainEventDispatcher dispatcher) : IdentityDbContext<ApplicationUser>(options)
{
    public DbSet<RefreshToken> RefreshTokens => Set<RefreshToken>();
    public DbSet<Governorate> Governorates => Set<Governorate>();
    public DbSet<City> Cities => Set<City>();
    public DbSet<Village> Villages => Set<Village>();
    public DbSet<CollectorVillage> CollectorVillages => Set<CollectorVillage>();
    public DbSet<Customer> Customers => Set<Customer>();
    public DbSet<Department> Departments => Set<Department>();
    public DbSet<Employee> Employees => Set<Employee>();
    public DbSet<Product> Products => Set<Product>();
    public DbSet<Installment> Installments => Set<Installment>();
    public DbSet<Supplier> Suppliers => Set<Supplier>();
    public DbSet<Order> Orders => Set<Order>();
    public DbSet<OrderDetail> OrderDetails => Set<OrderDetail>();
    public DbSet<SaleOrder> SaleOrders => Set<SaleOrder>();
    public DbSet<PurchaseOrder> PurchaseOrders => Set<PurchaseOrder>();
    public DbSet<ReturnSaleOrder> ReturnSaleOrders => Set<ReturnSaleOrder>();
    public DbSet<ReturnPurchaseOrder> ReturnPurchaseOrders => Set<ReturnPurchaseOrder>();
    public DbSet<InstallmentedSaleOrder> InstallmentSaleOrders => Set<InstallmentedSaleOrder>();
    public DbSet<Maintenance> Maintenances => Set<Maintenance>();
    public DbSet<CustomerInstallment> CustomerInstallments => Set<CustomerInstallment>();
    public DbSet<ProductInstallment> ProductInstallments => Set<ProductInstallment>();
    public DbSet<Candle> Candles => Set<Candle>();
    public DbSet<CustomerMaintenance> CustomerMaintenances => Set<CustomerMaintenance>();
    public DbSet<MaintenanceDetail> MaintenanceDetails => Set<MaintenanceDetail>();
    public DbSet<ProductCategory> ProductCategories => Set<ProductCategory>();
    public DbSet<FilterCandle> FilterCandels => Set<FilterCandle>();
    public DbSet<SalesTeam> SalesTeams => Set<SalesTeam>();
    public DbSet<CustomerProplem> CustomerProplems => Set<CustomerProplem>();
    public DbSet<MasterTable> Masters => Set<MasterTable>();
    public DbSet<SlaveTable> Slaves => Set<SlaveTable>();


    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly(), x => x.GetInterfaces().Any(i =>
        i.IsGenericType &&
        i.GetGenericTypeDefinition() == typeof(IEntityTypeConfiguration<>)
        && typeof(IV1Configuration).IsAssignableFrom(x)));
        base.OnModelCreating(modelBuilder);

    }
    public override async Task<int> SaveChangesAsync(CancellationToken cancellationToken = new())
    {
        int result = await base.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        if(dispatcher == null)
            return result;
        var entitiesWithEvents = ChangeTracker.Entries<BaseEntity>()
            .Select(e => e.Entity)
            .Where(e => e.DomainEvents.Any())
            .ToArray();
        await dispatcher.DispatchAndClearEvents(entitiesWithEvents);
        return result;
    }
    public override int SaveChanges()
    {
        return SaveChangesAsync().GetAwaiter().GetResult();
    }

}
