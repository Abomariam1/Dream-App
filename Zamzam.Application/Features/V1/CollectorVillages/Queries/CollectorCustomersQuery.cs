using Dream.Application.DTOs.V1.Customers;
using Dream.Application.Interfaces.Repositories;
using Dream.Domain.V1.Entites;
using Dream.Shared;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Dream.Application.Features.V1.CollectorVillages.Queries;

public record CollectorCustomersQuery(Guid CollectorId) : IRequest<Result<IEnumerable<CollectorCustomerDto>>>;
internal class CollectorCustomersQueryHandler(IUnitOfWork unitOfWork) : IRequestHandler<CollectorCustomersQuery, Result<IEnumerable<CollectorCustomerDto>>>
{
    public async Task<Result<IEnumerable<CollectorCustomerDto>>> Handle(CollectorCustomersQuery request, CancellationToken cancellationToken)
    {
        DateTime currentDate = DateTime.Now;
        DateTime orderDate;
        if (currentDate.Day < 11)
            orderDate = new(currentDate.AddMonths(-1).Year, currentDate.AddMonths(-1).Month, 11);
        else
            orderDate = new(currentDate.Year, currentDate.Month, 11);

        var collectorVillages = unitOfWork.Repository<CollectorVillage>().Entities
                .Include(cv => cv.Village)
                .Where(cv => cv.CollectorId == request.CollectorId);

        var installmentOrders = unitOfWork.Repository<InstallmentedSaleOrder>().Entities
            .Include(x => x.Customer)
            .Where(iso => iso.OrderDate < orderDate && !iso.IsReturned);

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
                    Notes = order.Customer.Notes,
                    VillageName = village.Village!.ArabicName
                });

        var orderDetails = unitOfWork.Repository<OrderDetail>().Entities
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
                    ItemCount = detail.Quantity,
                    ItemName = detail.Product.Name ?? string.Empty
                });

        var customersWithInstallments = unitOfWork.Repository<CustomerInstallment>().Entities
            .Include(ci => ci.ProductInstallments)
            .Where(ci => ci.Balance > 0 && !ci.IsDeleted && ci.LastPayment < orderDate);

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
                    ProductName = order.ItemName,
                    ProductsCount = order.ItemCount,
                    LastPayment = customer.LastPayment,
                    TotalPayed = customer.ProductInstallments != null ? customer.ProductInstallments.Sum(inst => inst.InstalmentValue) : 0,
                    VillageName = order.VillageName
                });
        if (result is null)
            return await Result<IEnumerable<CollectorCustomerDto>>.FailureAsync("لم يتم ايجاد عملاء ");
        return await Result<IEnumerable<CollectorCustomerDto>>.SuccessAsync(result);
    }
}

