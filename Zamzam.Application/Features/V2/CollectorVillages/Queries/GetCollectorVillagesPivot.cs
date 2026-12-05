using Dream.Application.DTOs.V2.Pivots;
using Dream.Application.Interfaces.Repositories;
using Dream.Shared;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System.Data;

namespace Dream.Application.Features.V2.CollectorVillages.Queries;

public record GetCollectorVillagesPivot : IRequest<Result<IEnumerable<VillgaesItemsPivot>>>;

internal class GetCollectorVillagesPivotHandler(IZamzamDb context) : IRequestHandler<GetCollectorVillagesPivot, Result<IEnumerable<VillgaesItemsPivot>>>
{
    public async Task<Result<IEnumerable<VillgaesItemsPivot>>> Handle(GetCollectorVillagesPivot request, CancellationToken cancellationToken)
    {
        DateTime current = DateTime.Now;
        DateTime fromDate, toDate;
        fromDate = new(current.AddMonths(-1).Year, current.AddMonths(-1).Month, 23);
        toDate = new(current.Year, current.Month, 22);


        var result = context.InstallmentSaleOrders
                .Include(x => x.OrderDetails)
                .ThenInclude(x => x.Product)
                .Include(x => x.Customer)
                .ThenInclude(x => x!.Village)
                .Where(x => !x.IsReturned &&
                x.OrderDate >= fromDate && x.OrderDate <= toDate)
                .SelectMany(o => o.OrderDetails,
                (o, od) => new { o.Customer!.Village, od.Product, od.Quantity })
                .Join(context.CollectorVillages
                .Include(x => x.Employee),
                x => x.Village!.Id,
                s => s.VillageId,
                (o, c) => new
                {
                    VillageName = o.Village!.ArabicName,
                    ProductName = o.Product!.Name,
                    Quantity = o.Quantity,
                    CollectorName = c.Employee!.Name
                })
                .GroupBy(x =>
                new
                {
                    x.VillageName,
                    x.ProductName,
                    x.CollectorName,
                })
                .Select(x => new VillgaesItemsPivot
                {
                    VillageName = x.Key.VillageName,
                    ProductName = x.Key.ProductName,
                    Quantity = x.Sum(x => x.Quantity),
                    CollectorName = x.Key.CollectorName
                }).ToList();

        return await Result<IEnumerable<VillgaesItemsPivot>>.SuccessAsync(result);

    }
}
