using Microsoft.EntityFrameworkCore;
using Zamzam.Domain.V2.Entites;

namespace Zamzam.Application.Interfaces.Repositories;

public interface IZamzamDb
{
    public DbContext DbContext { get; }
    public DbSet<RefreshToken> RefreshTokens { get; }
    public DbSet<Governorate> Governorates { get; }
    public DbSet<City> Cities { get; }
    public DbSet<Village> Villages { get; }
    public DbSet<CollectorVillage> CollectorVillages { get; }
    public DbSet<Customer> Customers { get; }
    public DbSet<Department> Departments { get; }
    public DbSet<Employee> Employees { get; }
    public DbSet<Product> Products { get; }
    public DbSet<Installment> Installments { get; }
    public DbSet<Supplier> Suppliers { get; }
    public DbSet<Order> Orders { get; }
    public DbSet<OrderDetail> OrderDetails { get; }
    public DbSet<SaleOrder> SaleOrders { get; }
    public DbSet<PurchaseOrder> PurchaseOrders { get; }
    public DbSet<ReturnSaleOrder> ReturnSaleOrders { get; }
    public DbSet<ReturnPurchaseOrder> ReturnPurchaseOrders { get; }
    public DbSet<InstallmentedSaleOrder> InstallmentSaleOrders { get; }
    public DbSet<CustomerInstallment> CustomerInstallments { get; }
    public DbSet<Maintenance> Maintenances { get; }
    public DbSet<Candle> Candles { get; }
    public DbSet<CustomerMaintenance> CustomerMaintenances { get; }
    public DbSet<MaintenanceDetail> MaintenanceDetails { get; }
    public DbSet<ProductCategory> ProductCategories { get; }
    public DbSet<FilterCandle> FilterCandels { get; }
    public DbSet<CustomerProplem> CustomerProplems { get; }
    public DbSet<SalesTeam> SalesTeams { get; }
    public DbSet<ProductInstallment> ProductInstallments { get; }


    Task<int> SaveChangesAsync(CancellationToken cancellationToken = new());
    int SaveChanges();

}
