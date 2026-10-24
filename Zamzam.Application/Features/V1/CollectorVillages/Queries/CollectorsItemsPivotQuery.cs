using MediatR;
using Microsoft.EntityFrameworkCore;
using Zamzam.Application.DTOs.V1.Pivots;
using Zamzam.Application.Interfaces.Repositories;
using Zamzam.Domain.V1.Entites;
using Zamzam.Shared;

namespace Zamzam.Application.Features.V1.CollectorVillages.Queries;

public record CollectorsItemsPivotQuery : IRequest<Result<List<CollectorsItemsQuentityDto>>>;

public class CollectorsItemsPivotHandler(IUnitOfWork unitOfWork) : IRequestHandler<CollectorsItemsPivotQuery, Result<List<CollectorsItemsQuentityDto>>>
{
    public async Task<Result<List<CollectorsItemsQuentityDto>>> Handle(CollectorsItemsPivotQuery request, CancellationToken cancellationToken)
    {
        DateTime PayedDate = new(DateTime.Now.Year, DateTime.Now.Month, 1);

        var result = unitOfWork.Repository<CustomerInstallment>().Entities
            .Include(x => x.Customer)
            .ThenInclude(v => v!.Village)
            .Where(x => x.Balance > 0 || x.LastPayment >= PayedDate)
            .Select(x => new
            {
                x.CustomerId,
                x.Customer!.VillageId,
            })
            .Join(unitOfWork.Repository<InstallmentedSaleOrder>().Entities
            .Include(x => x.OrderDetails)
            .ThenInclude(x => x.Item)
            .Include(x => x.Customer)
            .Where(x => !x.IsDeleted && !x.IsReturned)
            .SelectMany(od => od.OrderDetails,
            (o, od) => new
            {
                o.CustomerId,
                //od.Product,
                od.Quantity,
            }),
            c => c.CustomerId,
            i => i.CustomerId,
            (c, i) => new
            {
                c.CustomerId,
                c.VillageId,
                //roductName = i.Product.Name,
                i.Quantity,
            })
            .Join(unitOfWork.Repository<CollectorVillage>().Entities
            .Include(x => x.Employee)
            .Select(v => new
            {
                v.VillageId,
                v.Employee
            }),
            x => x.VillageId,
            x => x.VillageId,
            (c, e) => new
            {
                CollectorName = e.Employee!.Name,
                //c.roductName,
                c.Quantity
            })
            .GroupBy(x => new
            {
                x.CollectorName,
                //x.roductName,
            })
            .Select(x => new CollectorsItemsQuentityDto
            {
                CollectorName = x.Key.CollectorName,
                //roductName = x.Key.roductName,
                Quantity = x.Sum(x => x.Quantity)
            })
            .ToList();
        return await Result<List<CollectorsItemsQuentityDto>>.SuccessAsync(result);

    }
}
