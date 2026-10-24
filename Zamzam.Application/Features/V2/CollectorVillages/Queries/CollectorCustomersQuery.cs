using MediatR;
using Microsoft.EntityFrameworkCore;
using Zamzam.Application.DTOs.V2.Customers;
using Zamzam.Application.Interfaces.Repositories;
using Zamzam.Shared;

namespace Zamzam.Application.Features.V2.CollectorVillages.Queries;

public record CollectorCustomersQuery(Guid CollectorId) : IRequest<Result<IEnumerable<CollectorCustomerDto>>>;
internal class CollectorCustomersQueryHandler(IZamzamDb context) : IRequestHandler<CollectorCustomersQuery, Result<IEnumerable<CollectorCustomerDto>>>
{
    public async Task<Result<IEnumerable<CollectorCustomerDto>>> Handle(CollectorCustomersQuery request, CancellationToken cancellationToken)
    {
        DateTime currentDate = DateTime.Now;
        DateTime orderDate;
        if(currentDate.Day < 21)
            orderDate = new(currentDate.AddMonths(-1).Year, currentDate.AddMonths(-1).Month, 21);
        else
            orderDate = new(currentDate.Year, currentDate.Month, 21);
        //get villages for collector
        var collectorVillages = context.CollectorVillages
                .Include(cv => cv.Village)
                .Where(cv => cv.CollectorId == request.CollectorId);

        //get installment Sale orders that less than day 21 

        var installmentOrders = context.InstallmentSaleOrders
            .Include(x => x.Customer)
            .Where(so => so.OrderDate < orderDate && !so.IsReturned);

        var joinedOrders = collectorVillages
            .Join(installmentOrders,
                village => village.VillageId,
                order => order.Customer!.VillageId,
                (village, order) => new
                {
                    order.CustomerId,
                    OrderId = order.Id,
                    CustomerName = order.Customer!.Name ?? string.Empty,
                    CustomerPhone = !string.IsNullOrWhiteSpace(order.Customer.Phone1) ?
                        !string.IsNullOrWhiteSpace(order.Customer.Phone2) ?
                            $"{order.Customer.Phone1} - {order.Customer.Phone2}" :
                                $"{order.Customer.Phone1}"
                        :
                        "",
                    CustomerAddress = order.Customer.Address1,
                    order.Customer.Notes,
                    VillageName = village.Village!.ArabicName
                });

        var orderDetails = context.OrderDetails
            .Include(od => od.Product)
            .Where(od => !(od.IsReturned || od.IsDeleted));

        var ordersWithDetails = joinedOrders
            .GroupJoin(orderDetails,
                order => order.OrderId,
                detail => detail.OrderId,
                (order, details) => new { Order = order, Details = details })
            .SelectMany(
                orderDetailsGroup => orderDetailsGroup.Details.DefaultIfEmpty(),
                (orderDetailsGroup, detail) => new
                {
                    orderDetailsGroup.Order.CustomerId,
                    orderDetailsGroup.Order.CustomerName,
                    orderDetailsGroup.Order.CustomerPhone,
                    orderDetailsGroup.Order.CustomerAddress,
                    orderDetailsGroup.Order.Notes,
                    orderDetailsGroup.Order.VillageName,
                    ProductCount = detail.Quantity,
                    ProductName = detail.Product.Name ?? string.Empty
                });

        var customersWithInstallments = context.CustomerInstallments
            .Where(ci => ci.Balance > 0);

        var result = ordersWithDetails
            .Join(customersWithInstallments,
                order => order.CustomerId,
                customer => customer.CustomerId,
                (order, customer) => new CollectorCustomerDto
                {
                    CustomerId = customer.CustomerId,
                    CustomerName = order.CustomerName,
                    CustomerPhone = order.CustomerPhone ?? string.Empty,
                    CustomerAddress = order.CustomerAddress ?? string.Empty,
                    Notes = order.Notes ?? string.Empty,
                    Balance = customer.Balance,
                    ProductName = order.ProductName,
                    ProductsCount = order.ProductCount,
                    LastPayment = customer.LastPayment,
                    TotalPayed = customer.CustomerInstallmentDetails.Sum(x => x.InstalmentsPaid),
                    VillageName = order.VillageName
                });
        if(result is null)
            return await Result<IEnumerable<CollectorCustomerDto>>.FailureAsync("لم يتم ايجاد عملاء ");
        return await Result<IEnumerable<CollectorCustomerDto>>.SuccessAsync(result);
    }
}

