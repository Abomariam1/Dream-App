using MediatR;
using Microsoft.EntityFrameworkCore;
using Zamzam.Application.DTOs.V1;
using Zamzam.Application.DTOs.V1.Customers;
using Zamzam.Application.DTOs.V1.Lite;
using Zamzam.Application.Interfaces.Repositories;
using Zamzam.Domain.V1.Entites;
using Zamzam.Domain.V1.Types;
using Zamzam.Shared;

namespace Zamzam.Application.Features.V1.Sales.Queries;

public record GetSalesOrdersByCustomersQuery(int CustomersId) : IRequest<Result<List<SaleResponse>>>;

internal class GetSalesOrdersByCustomersQueryHandler(IUnitOfWork unitOfWork) : IRequestHandler<GetSalesOrdersByCustomersQuery, Result<List<SaleResponse>>>
{
    public async Task<Result<List<SaleResponse>>> Handle(GetSalesOrdersByCustomersQuery request, CancellationToken cancellationToken)
    {
        List<SaleResponse>? orders = [];

        orders = [.. unitOfWork.Repository<SaleOrder>().Entities
                 .Include(s => s.OrderDetails)
                 .ThenInclude(x => x.Item)
                 .Include(s => s.Customer)
                 .Include(s => s.SalesTeams)
                 .Include(s => s.Employee)
                 .Where(o => o.CustomerId == request.CustomersId && !o.IsReturned)
                 .Select(r => new SaleResponse()
                 {
                     OrderId = r.Id,
                     CustomerLite = new CustomerLiteDto(r.CustomerId, r.Customer != null? r.Customer.Name:""),
                     OrderDate = r.OrderDate,
                     TotalPrice = r.TotalPrice,
                     TotalDiscount = r.TotalDiscount,
                     TotalPayed = r.TotalPayed,
                     TotalRemaining = r.TotalRemaining,
                     IsReturned = r.IsReturned,
                     InvoiceType = r.InvoiceType == InvoiceType.Cash ? 0 : 1,
                     EmployeeLite = new EmployeeLiteDto
                     {
                         EmployeeId = r.EmployeeId,
                         EmployeeName = r.Employee != null? r.Employee.Name:""
                     },
                     OrderDetails = r.OrderDetails.Select(s => new OrderDetailsDto
                     {
                         ItemId = s.ItemId,
                         ItemName = s.Item != null ? s.Item.Name:"",
                         OrderId = s.OrderId,
                         Price = s.Price,
                         Quantity = s.Quantity,
                         Discount = s.Discount,
                         Total = s.TotalPrice,
                         }).ToList(),
                     SalesTeam =r.SalesTeams != null ? r.SalesTeams.Select(o => new SalesTeamDto()
                     {
                         SaleName =o.Employee != null? o.Employee.Name :""
                     }).ToList(): new List<SalesTeamDto>()
                 })];
        foreach(var order in orders)
        {
            if(order.InvoiceType == 1)
            {
                InstallmentedSaleOrder? installment = unitOfWork.Repository<InstallmentedSaleOrder>().GetById(order.OrderId);
                order.InstallmentValue = installment.InstallmentValue;
                order.InstallmentPeriodInMonths = installment.InstallmentPeriodInMonths;
                order.EndOfInstallmentDate = installment.EndOfInstallmentDate;
            }
        }
        ;

        return orders is not null ? await Result<List<SaleResponse>>.SuccessAsync(orders)
            : await Result<List<SaleResponse>>.FailureAsync("فشل في جلب البيانات");
    }
}
