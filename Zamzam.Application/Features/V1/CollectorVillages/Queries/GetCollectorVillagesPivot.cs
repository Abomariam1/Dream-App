using MediatR;
using Microsoft.EntityFrameworkCore;
using System.Data;
using Zamzam.Application.DTOs.V1.Pivots;
using Zamzam.Application.Interfaces.Repositories;
using Zamzam.Domain.V1.Entites;
using Zamzam.Shared;

namespace Zamzam.Application.Features.V1.CollectorVillages.Queries;

public record GetCollectorVillagesPivot : IRequest<Result<IEnumerable<VillgaesItemsPivot>>>;

internal class GetCollectorVillagesPivotHandler(IUnitOfWork unitOfWork) : IRequestHandler<GetCollectorVillagesPivot, Result<IEnumerable<VillgaesItemsPivot>>>
{
    public async Task<Result<IEnumerable<VillgaesItemsPivot>>> Handle(GetCollectorVillagesPivot request, CancellationToken cancellationToken)
    {
        DateTime current = DateTime.Now;
        DateTime fromDate, toDate;
        fromDate = new(current.AddMonths(-1).Year, current.AddMonths(-1).Month, 20);
        toDate = new(current.Year, current.Month, 22);

        var result = unitOfWork.Repository<InstallmentedSaleOrder>().Entities
                .Include(x => x.OrderDetails)
                .ThenInclude(x => x.Item)
                .Include(x => x.Customer)
                .ThenInclude(x => x!.Village)
                .Where(x => !x.IsReturned &&
                x.OrderDate >= fromDate && x.OrderDate <= toDate)
                .SelectMany(o => o.OrderDetails,
                (o, od) => new { o.Customer!.Village, od.Item, od.Quantity })
                .Join(unitOfWork.Repository<CollectorVillage>().Entities
                .Include(x => x.Employee),
                x => x.Village!.Id,
                s => s.VillageId,
                (o, c) => new
                {
                    VillageName = o.Village!.ArabicName,
                    ItemName = o.Item!.Name,
                    Quantity = o.Quantity,
                    CollectorName = c.Employee!.Name
                })
                .GroupBy(x =>
                new
                {
                    x.VillageName,
                    x.ItemName,
                    x.CollectorName,
                })
                .Select(x => new VillgaesItemsPivot
                {
                    VillageName = x.Key.VillageName,
                    ItemName = x.Key.ItemName,
                    Quantity = x.Sum(x => x.Quantity),
                    CollectorName = x.Key.CollectorName
                }).ToList();

        return await Result<IEnumerable<VillgaesItemsPivot>>.SuccessAsync(result);

    }
}
