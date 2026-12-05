using Dream.Application.DTOs.V1.Sales;
using Dream.Application.Interfaces.Repositories;
using Dream.Domain.V1.Entites;
using Dream.Shared;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Dream.Application.Features.V1.ReturnSales.Queries;

public record ReturnSalesRepresintativeItemsQuery(Guid RepresintativeId, DateTime FromDate) : IRequest<Result<List<SalesRepresintativesItemsDto>>>;
internal class ReturnSalesRepresintativeItemsQueryHandler(IUnitOfWork unitOfWork) : IRequestHandler<ReturnSalesRepresintativeItemsQuery, Result<List<SalesRepresintativesItemsDto>>>
{
    public async Task<Result<List<SalesRepresintativesItemsDto>>> Handle(ReturnSalesRepresintativeItemsQuery request, CancellationToken cancellationToken)
    {
        try
        {
            List<SalesRepresintativesItemsDto>? items = [.. unitOfWork.Repository<ReturnSaleOrder>().Entities
            .Include(x => x.OrderDetails)
            .ThenInclude(x => x.Product)
            .Include(x => x.Customer)
            .ThenInclude(x => x.Village)
            .Include(x => x.Employee)
            .Where(x =>
            x.OrderDate.Date >= request.FromDate
            //&& x.RecipientId == request.RepresintativeId
            )
            .Join(unitOfWork.Repository<SaleOrder>().Entities.
            Where(x => x.EmployeeId == request.RepresintativeId),
            x => x.ContractId,
            o => o.Id,
            (re, so) => new { re })
            .Join(unitOfWork.Repository<OrderDetail>().Entities,
            x => x.re.Id,
            x => x.OrderId,
            (od,dd)=> new {dd})
            .GroupBy(gg => gg.dd.Product.Name)
            .Select(c => new SalesRepresintativesItemsDto
            {
                ProductName = c.Key ?? string.Empty,
                ProductCount = c.Sum(x => x.dd.Quantity)
            })
            //.ToList()
            //.GroupBy(g => g.OrderDetails.Select(od => od.Product.Name))
            //.SelectMany(c => new SalesRepresintativesItemsDto
            //{
            //    ProductName = c.Key.FirstOrDefault() ?? string.Empty,
            //    ProductCount = c.Sum(x => x.OrderDetails.Count)
            //})
            ];



            return items is not null ? await Result<List<SalesRepresintativesItemsDto>>.SuccessAsync(items) :
                await Result<List<SalesRepresintativesItemsDto>>.FailureAsync("لم يتم العثور على بيانات");
        } catch(Exception ex)
        {
            return await Result<List<SalesRepresintativesItemsDto>>.FailureAsync(ex.Message);
        }
    }
}
