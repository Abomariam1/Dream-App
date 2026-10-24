using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using System.Reflection;
using Zamzam.Application.Interfaces.Repositories;
using Zamzam.Domain.V2.Common;
using Zamzam.Domain.V2.Entites;
using Zamzam.EF.Configurations.Common;

namespace Zamzam.EF.Context;

public class ZamzamDbContext(DbContextOptions<ZamzamDbContext> options) : IdentityDbContext<ZamzamUser>(options), IZamzamDb
{
    public DbContext DbContext => this;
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
    public DbSet<CustomerInstallment> CustomerInstallments => Set<CustomerInstallment>();
    public DbSet<Maintenance> Maintenances => Set<Maintenance>();
    public DbSet<Candle> Candles => Set<Candle>();
    public DbSet<CustomerMaintenance> CustomerMaintenances => Set<CustomerMaintenance>();
    public DbSet<MaintenanceDetail> MaintenanceDetails => Set<MaintenanceDetail>();
    public DbSet<ProductCategory> ProductCategories => Set<ProductCategory>();
    public DbSet<FilterCandle> FilterCandels => Set<FilterCandle>();
    public DbSet<CustomerProplem> CustomerProplems => Set<CustomerProplem>();
    public DbSet<SalesTeam> SalesTeams => Set<SalesTeam>();
    public DbSet<ProductInstallment> ProductInstallments => Set<ProductInstallment>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly(), x => x.GetInterfaces().Any(i =>
        i.IsGenericType &&
        i.GetGenericTypeDefinition() == typeof(IEntityTypeConfiguration<>)
        && typeof(IV2Configuration).IsAssignableFrom(x)));
        base.OnModelCreating(modelBuilder);
    }
    public override async Task<int> SaveChangesAsync(CancellationToken cancellationToken = new())
    {
        int result = await base.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        var entitiesWithEvents = ChangeTracker.Entries<BaseEntity>()
            .Select(e => e.Entity)
            .Where(e => e.DomainEvents.Count != 0)
            .ToArray();
        return result;
    }
    public override int SaveChanges()
    {
        return SaveChangesAsync().GetAwaiter().GetResult();
    }
}
