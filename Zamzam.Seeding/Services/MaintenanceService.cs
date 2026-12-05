using Dream.Domain.V1.Entites;
using Dream.EF.Context;
using Microsoft.EntityFrameworkCore;

namespace Dream.Seeding.Services;

public class MaintenanceService(ApplicationDbContext dbContext)
{

    public void FixCustomerMaintenances()
    {
        List<FilterCandle>? candles = [.. dbContext.Set<FilterCandle>()
            .Include(x => x.Candle)];

        var maintenances = dbContext.Set<Maintenance>()
            .Include(x => x.OrderDetails)
            .Where(x => !x.IsDeleted)
            .ToList();
        maintenances.ForEach(maintenance =>
        {
            SaleOrder? order = dbContext.Set<SaleOrder>()
            .First(x => x.Id == maintenance.OrderDetails!.OrderId);
            var itemCandels = candles
            .Where(x => x.FilterId == maintenance.ProductId).ToList();
            itemCandels.ForEach(candle =>
            {
                var cus = new CustomerMaintenance
                {
                    Maintenance = maintenance,
                    CandelType = candle.Candle!.CandelType,
                    LastDate = order.OrderDate,
                    NextDate = order.OrderDate.AddMonths(candle.Candle.LifeExpectancy),
                    CreatedBy = Guid.Parse("00000000-0000-0000-0000-000000000001")
                };
                var addedCust = dbContext.Set<CustomerMaintenance>().Add(cus);
                dbContext.SaveChanges();
            });
        });
    }

    //public void AddCustmerMaintenances()
    //{
    //    List<FilterCandle>? candles = [.. dbContext.Set<FilterCandle>()
    //        .Include(x => x.Candle)];
    //    var orders = dbContext.Set<SaleOrder>()
    //        .Where(x => !x.IsDeleted)
    //        .Join(dbContext.Set<OrderDetail>()
    //        .Where(x => x.ProductId < 5 && !x.IsDeleted),
    //        x => x.Id,
    //        x => x.OrderId,
    //        (ord, od) => new
    //        {
    //            ord.OrderDate,
    //            od.Id,
    //            od.ItemId,
    //            ord.CustomerId,
    //        }).ToList();
    //    orders.ForEach(x =>
    //    {
    //        var maintenance = new Maintenance
    //        {
    //            ItemId = x.ItemId,
    //            CustomerId = x.CustomerId,
    //            OrderId = x.Id,
    //            CreatedBy = "Mostafa"
    //        };
    //        var newMaintenance = dbContext.Set<Maintenance>().Add(maintenance).Entity;
    //        var cands = candles.Where(f => f.FilterId == x.ItemId).ToList();
    //        cands.ForEach(c =>
    //        {
    //            var cust = new CustomerMaintenance
    //            {
    //                Maintenance = newMaintenance,
    //                CandelType = c.Candle!.CandelType,
    //                LastDate = x.OrderDate,
    //                NextDate = x.OrderDate.AddMonths(c.Candle.LifeExpectancy),
    //                CreatedBy = "Mostafa"
    //            };
    //            _ = dbContext.Set<CustomerMaintenance>().Add(cust).Entity;
    //        });
    //        dbContext.SaveChanges();
    //    });
    //}

    //public void DeleteCusts()
    //{
    //    var maintenances = dbContext.Set<SaleOrder>()
    //        .Where(x => !x.IsReturned)
    //        .Join(dbContext.Set<OrderDetail>()
    //        .Where(x => x.ProductId < 5 && x.IsReturned),
    //        x => x.Id,
    //        x => x.OrderId,
    //        (ord, od) => new
    //        {
    //            ord.OrderDate,
    //            od.Id,
    //            od.ItemId,
    //            ord.CustomerId,
    //        })
    //        .Join(dbContext.Set<Maintenance>()
    //        .Include(x => x.CustomerMaintenances),
    //        x => x.Id,
    //        x => x.OrderId,
    //        (ordr, main) => new
    //        {
    //            main,
    //            main.CustomerMaintenances,
    //        })
    //        .ToList();
    //    int x = 0;
    //    maintenances.ForEach(x =>
    //    {
    //        dbContext.Set<CustomerMaintenance>().RemoveRange(x.CustomerMaintenances);
    //        dbContext.Set<Maintenance>().Remove(x.main);
    //        dbContext.SaveChanges(true);
    //    });

    //}

}

