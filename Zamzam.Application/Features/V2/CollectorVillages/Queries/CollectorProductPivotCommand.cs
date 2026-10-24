using MediatR;
using Microsoft.EntityFrameworkCore;
using Zamzam.Application.DTOs.V2.Pivots;
using Zamzam.Application.Interfaces.Repositories;
using Zamzam.Shared;

namespace Zamzam.Application.Features.V2.CollectorVillages.Queries;

public record CollectorProductPivotCommand : IRequest<Result<List<CollectorProductsPivot>>>;
internal class CollectorItemPivotCommandHandler(IZamzamDb
    context) : IRequestHandler<CollectorProductPivotCommand, Result<List<CollectorProductsPivot>>>
{
    public async Task<Result<List<CollectorProductsPivot>>> Handle(CollectorProductPivotCommand request, CancellationToken cancellationToken)
    {
        DateTime PayedDate = new(DateTime.Now.Year, DateTime.Now.Month, 1);
        DateTime payedDateCondesion = new(PayedDate.AddMonths(-1).Year, PayedDate.AddMonths(-1).Month, 23);
        var result = context.CollectorVillages
            .Include(x => x.Employee)
            .Include(x => x.Village)
            .Join(context.Customers,
            x => x.VillageId,
            x => x.VillageId,
            (v, c) => new
            {
                CustomerId = c.Id,
                v.VillageId,
                CollectorName = v.Employee!.Name,
                v.CollectorId,
            })
            .Join(context.InstallmentSaleOrders
            .Include(x => x.OrderDetails)
            .Where(x => x.OrderDate < payedDateCondesion
            && !(x.IsReturned || x.IsDeleted))
            .SelectMany(x => x.OrderDetails
            .Where(x => !(x.IsReturned || x.IsDeleted))
            .DefaultIfEmpty()
            , (iso, od) => new
            {
                iso.CustomerId,
                ProductsCount = od!.Quantity
            }),
            x => x.CustomerId,
            x => x.CustomerId, (v, s) => new
            {
                v.CollectorId,
                v.CustomerId,
                v.CollectorName,
                s.ProductsCount,
            })
            .Join(context.CustomerInstallments
            .Where(x => !x.IsDeleted),
            x => x.CustomerId,
            x => x.CustomerId,
            (v, c) => new
            {
                v.CollectorId,
                v.CollectorName,
                v.ProductsCount,
                HaveToPay = c.CustomerInstallmentDetails != null ? c.CustomerInstallmentDetails.Sum(x => (x.TotalAmount - x.PaidAmount)) : 0m
            })
            .GroupBy(x => new { x.CollectorName, x.CollectorId })
            .Select(x => new CollectorProductsPivot
            {
                CollectorId = x.Key.CollectorId,
                CollectorName = x.Key.CollectorName,
                ProductCount = x.Sum(s => s.ProductsCount),
                TotalValue = x.Sum(s => s.HaveToPay),
            })
            .DefaultIfEmpty()
            .ToList();

        var collection = context.Installments
            .Where(x => x.PayedOn >= PayedDate)
            .GroupBy(x => x.EmployeeId)
            .Select(x => new
            {
                CollectorId = x.Key,
                TotalPayed = x.Sum(x => x.Value)
            });

        var final = result.GroupJoin(collection,
            x => x?.CollectorId,
            x => x.CollectorId,
            (r, c) => new
            {
                res = r,
                fi = c
            })
            .SelectMany(r => r.fi.DefaultIfEmpty(),
            (x, c) => new CollectorProductsPivot
            {
                CollectorId = x.res!.CollectorId,
                CollectorName = x.res.CollectorName,
                ProductCount = x.res.ProductCount,
                TotalValue = x.res.TotalValue,
                TotalPayed = c != null ? c.TotalPayed : 0
            })
            .ToList();
        return await Result<List<CollectorProductsPivot>>.SuccessAsync(final);
    }
}
