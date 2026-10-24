using MediatR;
using Microsoft.EntityFrameworkCore;
using Zamzam.Application.DTOs.V1.Sales;
using Zamzam.Application.Interfaces.Repositories;
using Zamzam.Domain.V1.Entites;
using Zamzam.Domain.V1.Types;
using Zamzam.Shared;

namespace Zamzam.Application.Features.V1.Sales.Queries;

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
                    ItemNames = string.Join(", ", orderCustomerInstallment.orderCustomerInstallment.orderCustomer.OrderDetails.Select(x => x.Item.Name)),
                    VillageName = orderCustomerInstallment.orderCustomerInstallment.orderCustomer.Customer.Village!.ArabicName ?? "",
                    SalesDate = orderCustomerInstallment.orderCustomerInstallment.orderCustomer.OrderDate,
                    ItemsCount = orderCustomerInstallment.orderCustomerInstallment.orderCustomer.OrderDetails.Count,
                    Total = orderCustomerInstallment.orderCustomerInstallment.orderCustomer.TotalPrice,
                    Payed = (orderCustomerInstallment.orderCustomerInstallment.installment.Installments != null ?
                    orderCustomerInstallment.orderCustomerInstallment.installment.Installments.Sum(x => x.Value) : 0) +
                    (orderCustomerInstallment.orderCustomerInstallment.orderCustomer.TotalPayed),
                    Remainnig = orderCustomerInstallment.orderCustomerInstallment.installment.Balance,
                    LastPayment = orderCustomerInstallment.orderCustomerInstallment.installment.LastPayment,
                    DelegateName = orderCustomerInstallment.orderCustomerInstallment.orderCustomer.Employee!.Name,
                    CollectorName = collector.Employee.Name ?? ""
                }).ToListAsync(cancellationToken);

        return Result<List<SalesInstallmentsBetweenDatesDto>>.Success(collection);
    }
}
