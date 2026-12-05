using Dream.Application.Interfaces.Repositories;
using Dream.Domain.V1.Entites;
using Dream.Domain.V1.Types;
using Microsoft.EntityFrameworkCore;

namespace Dream.Application.Features;

public class OrderDetalsCommand(List<OrderDetail> requestedODs, IUnitOfWork unitOfWork)
{
    public async Task<List<OrderDetail>> AddSell()
    {
        foreach(var order in requestedODs)
        {
            await DecreaseBalance(order);
        }
        return requestedODs;
    }

    public async Task<List<OrderDetail>> AddBuy()
    {
        foreach(var order in requestedODs)
        {
            await IncreaseBalance(order);
        }
        return requestedODs;
    }

    public async Task<List<OrderDetail>> DeleteSell()
    {

        foreach(var order in requestedODs)
        {
            Product? item = await unitOfWork.Repository<Product>().GetByIdAsync(order.ProductId);
            if(item != null)
            {
                item.Balance += order.Quantity;
            } else
                throw new ItemBalanceException($"الصنف {item!.Name} غير متوفر");

            await unitOfWork.Repository<Product>().UpdateAsync(item);
        }
        return requestedODs;
    }

    public async Task UpdateSell()
    {
        // Get Database Requested _orderDetails
        List<OrderDetail>? oldODs = [.. unitOfWork.Repository<OrderDetail>().Entities
            .Include(x => x.Order)
            .Where(x => x.OrderId == requestedODs.First().OrderId)];

        // UpdateSell the product balance for any products that have been added or removed.
        foreach(OrderDetail oldOD in oldODs)
        {
            if(requestedODs.FirstOrDefault(x => x.ProductId == oldOD.ProductId) == null)
            {
                var item = unitOfWork.Repository<Product>().Entities
                    .Include(x => x.ProductCategory)
                    .FirstOrDefault(x => x.Id == oldOD.ProductId);
                if(item!.ProductCategory!.FilterType != FilterType.None)
                {
                    var maintenance = unitOfWork.Repository<Maintenance>().Entities
                        .Include(x => x.CustomerMaintenances)
                        .FirstOrDefault(x => x.OrderId == oldOD.Id);
                    foreach(var main in maintenance!.CustomerMaintenances!)
                        _ = unitOfWork.Repository<CustomerMaintenance>().HardDelete(main);
                    _ = unitOfWork.Repository<Maintenance>().HardDelete(maintenance);
                }
                await unitOfWork.Repository<OrderDetail>().HardDeleteAsync(oldOD.Id);
                await IncreaseBalance(oldOD);
            }
        }

        // Compare the old order detail entities to the requested order detail entities,
        // and handel Product Balance
        foreach(OrderDetail requestedOD in requestedODs)
        {
            var order = unitOfWork.Repository<SaleOrder>().Entities
                      .First(x => x.Id == requestedOD.OrderId);
            var item = unitOfWork.Repository<Product>().Entities
                .Include(x => x.ProductCategory)

                .FirstOrDefault(x => x.Id == requestedOD.ProductId);
            if(item.ProductCategory.FilterType != FilterType.None)
            {
                var maintenance = await unitOfWork.Repository<Maintenance>().AddAsync(new Maintenance
                {
                    ProductId = requestedOD.ProductId,
                    OrderId = requestedOD.Id,
                    CustomerId = order.CustomerId
                });

                var filterCandles = unitOfWork.Repository<FilterCandle>().Entities
                    .Include(x => x.Candle)
                    .Where(x => x.FilterId == requestedOD.ProductId);
                foreach(var candle in filterCandles)
                    await unitOfWork.Repository<CustomerMaintenance>().AddAsync(new CustomerMaintenance
                    {
                        Maintenance = maintenance,
                        CandelType = candle.Candle.CandelType,
                        LastDate = order.OrderDate,
                        NextDate = order.OrderDate.AddMonths(candle.Candle.LifeExpectancy)
                    });
            }
            OrderDetail? oldOD = oldODs.Find(x => x.ProductId == requestedOD.ProductId);
            if(oldOD == null)
            {
                await unitOfWork.Repository<OrderDetail>().AddAsync(requestedOD);
                await DecreaseBalance(requestedOD);
            } else if(requestedOD.Quantity != oldOD.Quantity)
            {
                oldOD.Quantity = requestedOD.Quantity;
                oldOD.Price = requestedOD.Price;
                oldOD.TotalPrice = requestedOD.TotalPrice;
                await unitOfWork.Repository<OrderDetail>().UpdateAsync(oldOD);
                await UpdateBalance(requestedOD, oldOD, OrderType.Sell);
            }
        }
    }


    private async Task IncreaseBalance(OrderDetail order)
    {
        Product? item = await unitOfWork.Repository<Product>().GetByIdAsync(order.ProductId);
        if(item != null)
            item.Balance += order.Quantity;
        else
            throw new ItemBalanceException($"الصنف {item!.Name} غير متوفر");

        await unitOfWork.Repository<Product>().UpdateAsync(item);
    }
    private async Task DecreaseBalance(OrderDetail order)
    {
        Product? item = await unitOfWork.Repository<Product>().GetByIdAsync(order.ProductId);
        if(item != null)
        {
            if(item.Balance < order.Quantity || item.Balance == 0)
                throw new ItemBalanceException($"لا توجد كمية كافية للصنف {item.Name} في المخزن");
            item.Balance -= order.Quantity;
        } else
            throw new ItemBalanceException($"الصنف {item!.Name} غير متوفر");

        await unitOfWork.Repository<Product>().UpdateAsync(item);
    }
    private async Task UpdateBalance(OrderDetail requsted, OrderDetail old, OrderType orderType)
    {
        Product? item = await unitOfWork.Repository<Product>().GetByIdAsync(requsted.ProductId);
        if(item != null)
        {
            switch(orderType)
            {
                case OrderType.Purchase:
                case OrderType.SellReturns:
                    item.Balance += (requsted.Quantity - old.Quantity);
                    await unitOfWork.Repository<Product>().UpdateAsync(item);
                    break;
                case OrderType.Sell:
                case OrderType.PurchasReturns:
                case OrderType.Maintenance:
                    if((requsted.Quantity - old.Quantity) > 0 && (item.Balance < requsted.Quantity || item.Balance == 0))
                        throw new ItemBalanceException($"لا توجد كمية كافية للصنف {item.Name} في المخزن");
                    item.Balance -= (requsted.Quantity - old.Quantity);
                    await unitOfWork.Repository<Product>().UpdateAsync(item);
                    break;
                default:
                    break;
            }

        }
    }
}
