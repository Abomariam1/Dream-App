using Dream.Application.DTOs.V1.Pivots;
using Dream.Application.Interfaces.Repositories;
using Dream.Domain.V1.Entites;
using Dream.Domain.V1.Types;
using Dream.Shared;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System.Data;

namespace Dream.Application.Features.V1.Sales.Queries;

public record GetSalesRepresintativeItemsPivot(DateTime Date)
    : IRequest<Result<List<SalesRepreItemsObject>>>;

internal class GetSalesRepresintativeItemsPivotHandlera(IUnitOfWork unitOfWork)
    : IRequestHandler<GetSalesRepresintativeItemsPivot, Result<List<SalesRepreItemsObject>>>
{
    public async Task<Result<List<SalesRepreItemsObject>>> Handle(GetSalesRepresintativeItemsPivot request, CancellationToken cancellationToken)
    {

        List<SalesRepreItemsObject>? pivotData = [.. unitOfWork.Repository<Order>().Entities
            .Include(i => i.OrderDetails)
            .Include(e => e.Employee)
            .Where(x => x.OrderDate >=  request.Date.Date && x.OrderType == OrderType.Sell )
            .SelectMany(O => O.OrderDetails,
            (o,od) => new {od.Product,o.Employee,od.Quantity})
            .GroupBy(x => new {ItemName= x.Product.Name,EmployeeName = x.Employee.Name })
            .Select(g => new SalesRepreItemsObject
            {
                RepresintativeItem = g.Key.EmployeeName,
                ProductName = g.Key.ItemName,
                GrandQuantity = g.Sum(X => X.Quantity)
            })];

        return await Result<List<SalesRepreItemsObject>>.SuccessAsync(pivotData);
    }

    private DataTable ConvertToDataTable(Dictionary<string, Dictionary<Dictionary<string, string>, int>> pivotTable)
    {
        var result = new DataTable();

        //Add Columns
        result.Columns.Add("المناديب", typeof(string));
        foreach(var key in pivotTable.Keys.Distinct().OrderBy(d => d))
        {
            result.Columns.Add($"{key}", typeof(int));
        }

        // Add Rows

        foreach(var row in pivotTable)
        {
            var newRow = result.NewRow();
            //newRow[row.Key] = row.Key;
            foreach(var date in row.Value)
            {
                newRow["المناديب"] = date.Key;
                newRow[row.Key] = date.Value;

            }
            result.Rows.Add(newRow);


        }

        return result;
    }

}

