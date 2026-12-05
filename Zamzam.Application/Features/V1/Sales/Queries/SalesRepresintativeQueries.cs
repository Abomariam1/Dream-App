using Dream.Application.DTOs.V1.Sales;
using Dream.Application.Interfaces.Repositories;
using Dream.Domain.V1.Entites;
using Dream.Domain.V1.Types;
using Dream.Shared;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Dream.Application.Features.V1.Sales.Queries;

public record SalesRepresintativeQueries(DateTime FromDate, DateTime ToDate) : IRequest<Result<List<SalesRepresintativesOrdersQuery>>>;

internal class SalesCollectorQueriesHandler(IUnitOfWork unitOfWork) : IRequestHandler<SalesRepresintativeQueries, Result<List<SalesRepresintativesOrdersQuery>>>
{
    public async Task<Result<List<SalesRepresintativesOrdersQuery>>> Handle(SalesRepresintativeQueries request, CancellationToken cancellationToken)
    {
        try
        {
            List<SalesRepresintativesOrdersQuery>? result = [.. unitOfWork.Repository<SaleOrder>().Entities
                .Include(x => x.Employee)
                .Include(x => x.OrderDetails)
                .ThenInclude(x => x.Product)
                .Include(x => x.Customer)
                .ThenInclude(c => c!.Village)
                .ThenInclude(x => x!.City)
                .Where(x => x.OrderDate >= request.FromDate && x.OrderDate <= request.ToDate && !x.IsReturned)
                .Select(x => new SalesRepresintativesOrdersQuery
                {
                    CustomerName = x.Customer!.Name,
                    Phone = $"{x.Customer.Phone1},{x.Customer.Phone2}",
                    Address = x.Customer.Address1 ??"",
                    ProductCount = x.OrderDetails.Sum(x => x.Quantity),
                    ProductNames = string.Join(" ",x.OrderDetails.Select(x => x.Product.Name)),
                    VillageName = $"{x.Customer.Village!.ArabicName ??  string.Empty}, {x.Customer.Village.City!.ArabicName ?? string.Empty}",
                    SalesDate = x.OrderDate,
                    InvoiceType = x.InvoiceType == InvoiceType.Cash ? "كاش" : "اجل",
                    Payed = x.TotalPayed,
                    Remainnig = x.TotalRemaining,
                    Total = x.NetPrice,
                    EmployeeName = x.Employee!.Name
                })];

            return result is not null ? await Result<List<SalesRepresintativesOrdersQuery>>.SuccessAsync(result) :
                await Result<List<SalesRepresintativesOrdersQuery>>.FailureAsync("لم يتم العثور على بيانات");
        } catch(Exception ex)
        {
            return await Result<List<SalesRepresintativesOrdersQuery>>.FailureAsync(ex.Message);
        }
    }
}

