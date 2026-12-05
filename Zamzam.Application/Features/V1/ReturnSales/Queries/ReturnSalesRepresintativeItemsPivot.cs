using Dream.Application.DTOs.V1.Pivots;
using Dream.Application.Interfaces.Repositories;
using Dream.Domain.V1.Entites;
using Dream.Shared;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Dream.Application.Features.V1.ReturnSales.Queries;

public record ReturnSalesRepresintativeItemsPivot(DateTime FromDate) : IRequest<Result<List<SalesRepreItemsObject>>>;
internal class ReturnSalesRepresintativeItemsPivotHandler(IUnitOfWork unitOfWork) : IRequestHandler<ReturnSalesRepresintativeItemsPivot, Result<List<SalesRepreItemsObject>>>
{
    public async Task<Result<List<SalesRepreItemsObject>>> Handle(ReturnSalesRepresintativeItemsPivot request, CancellationToken cancellationToken)
    {
        List<SalesRepreItemsObject>? orders = [.. unitOfWork.Repository<ReturnSaleOrder>().Entities
            .Include(d => d.OrderDetails)
            .ThenInclude(x => x.Product)
            .Where(x => x.OrderDate >= request.FromDate)
            .Join(unitOfWork.Repository<SaleOrder>().Entities
            .Include(x => x.Employee),
            ro => ro.ContractId,
            so => so.Id,
            (ro, so) => new { ro.OrderDetails, so.Employee })
            .SelectMany(O => O.OrderDetails,
            (o, od) => new { od.Product, o.Employee, od.Quantity })
            .GroupBy(x => new
            {
                ItemName = x.Product.Name,
                EmployeeName = x.Employee.Name
            })
            .Select(g => new SalesRepreItemsObject
            {
                RepresintativeItem = g.Key.EmployeeName,
                ProductName = g.Key.ItemName,
                GrandQuantity = g.Sum(X => X.Quantity)
            })];


        //List<SalesRepreItemsObject>? pivotData = [.. unitOfWork.Repository<Order>().Entities
        //    .Include(i => i._orderDetails)
        //    .Include(e => e.Employee)
        //    .Where(x => x.OrderDate >=  request.FromDate.Date && x.OrderType == OrderType.SellReturns )
        //    .SelectMany(O => O._orderDetails,
        //    (o,od) => new {od.Product,o.Employee,od.Quantity})
        //    .GroupBy(x => new
        //    {
        //        roductName= x.Product.Name,
        //        RecipientName = x.Employee.Name
        //    })
        //    .Select(g => new SalesRepreItemsObject
        //    {
        //        RepresintativeItem = g.Key.RecipientName,
        //        roductName = g.Key.roductName,
        //        GrandQuantity = g.Sum(X => X.Quantity)
        //    })];

        return await Result<List<SalesRepreItemsObject>>.SuccessAsync(orders);

    }
}
