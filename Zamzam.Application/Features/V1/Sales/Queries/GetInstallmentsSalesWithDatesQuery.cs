using Dream.Application.DTOs.V1.Sales;
using Dream.Application.Interfaces.Repositories;
using Dream.Domain.V1.Entites;
using Dream.Domain.V1.Types;
using Dream.Shared;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Dream.Application.Features.V1.Sales.Queries;

public record GetInstallmentsSalesWithDatesQuery(DateTime StartDate, DateTime EndDate) :
    IRequest<Result<List<SalesInstallmentsBetweenDatesDto>>>;

internal class GetInstallmentsSalesWithDatesQueryHandler(IUnitOfWork unitOfWork) :
    IRequestHandler<GetInstallmentsSalesWithDatesQuery, Result<List<SalesInstallmentsBetweenDatesDto>>>
{
    public async Task<Result<List<SalesInstallmentsBetweenDatesDto>>> Handle(GetInstallmentsSalesWithDatesQuery request, CancellationToken cancellationToken)
    {
        var collection = await unitOfWork.Repository<SaleOrder>().Entities
            .Where(x => x.InvoiceType == InvoiceType.Installment)
            .Where(x => !x.IsReturned && !x.IsDeleted)
            .Where(x => x.OrderDate >= request.StartDate && x.OrderDate <= request.EndDate)
            .Include(x => x.Customer)
            .ThenInclude(x => x.Village)
            .Join(unitOfWork.Repository<CustomerInstallment>().Entities,
                orderCustomer => orderCustomer.Customer.Id,
                installment => installment.CustomerId,
                (orderCustomer, installment) => new { orderCustomer, installment })
            .GroupJoin(unitOfWork.Repository<CollectorVillage>().Entities
                .Include(x => x.Employee),
                orderCustomerInstallment => orderCustomerInstallment.orderCustomer.Customer.Village.Id,
                collector => collector.VillageId,
                (orderCustomerInstallment, collectors) => new { orderCustomerInstallment, collectors })
            .SelectMany(
                x => x.collectors.DefaultIfEmpty(),
                (orderCustomerInstallment, collector) => new SalesInstallmentsBetweenDatesDto
                {
                    CustomerName = orderCustomerInstallment.orderCustomerInstallment.orderCustomer.Customer.Name,
                    Phone = orderCustomerInstallment.orderCustomerInstallment.orderCustomer.Customer.Phone1 ?? "",
                    Address = orderCustomerInstallment.orderCustomerInstallment.orderCustomer.Customer.Address1 ?? "",
                    ProductName = string.Join(", ", orderCustomerInstallment.orderCustomerInstallment.orderCustomer.OrderDetails.Select(x => x.Product.Name)),
                    VillageName = orderCustomerInstallment.orderCustomerInstallment.orderCustomer.Customer.Village!.ArabicName ?? "",
                    SalesDate = orderCustomerInstallment.orderCustomerInstallment.orderCustomer.OrderDate,
                    ProductsCount = orderCustomerInstallment.orderCustomerInstallment.orderCustomer.OrderDetails.Count,
                    Total = orderCustomerInstallment.orderCustomerInstallment.orderCustomer.TotalPrice,
                    Payed = (orderCustomerInstallment.orderCustomerInstallment.installment.ProductInstallments != null ?
                    orderCustomerInstallment.orderCustomerInstallment.installment.ProductInstallments.Sum(x => x.Installments.Sum(i => i.Value)) : 0) +
                    (orderCustomerInstallment.orderCustomerInstallment.orderCustomer.TotalPayed),
                    Remainnig = orderCustomerInstallment.orderCustomerInstallment.installment.Balance,
                    LastPayment = orderCustomerInstallment.orderCustomerInstallment.installment.LastPayment,
                    DelegateName = orderCustomerInstallment.orderCustomerInstallment.orderCustomer.Employee!.Name,
                    CollectorName = collector.Employee.Name ?? ""
                }).ToListAsync(cancellationToken);

        return Result<List<SalesInstallmentsBetweenDatesDto>>.Success(collection);
    }
}
