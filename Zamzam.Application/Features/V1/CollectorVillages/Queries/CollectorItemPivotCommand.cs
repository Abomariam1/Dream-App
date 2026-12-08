using Dream.Application.DTOs.V1.Pivots;
using Dream.Application.Interfaces.Repositories;
using Dream.Domain.V1.Entites;
using Dream.Shared;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Dream.Application.Features.V1.CollectorVillages.Queries;

public record CollectorItemPivotCommand : IRequest<Result<List<CollectorItemsPivot>>>;
internal class CollectorItemPivotCommandHandler(IUnitOfWork unitOfWork) : IRequestHandler<CollectorItemPivotCommand, Result<List<CollectorItemsPivot>>>
{
    public async Task<Result<List<CollectorItemsPivot>>> Handle(CollectorItemPivotCommand request, CancellationToken cancellationToken)
    {
        var curent = DateTime.Today;

        var payedDateCondesion = curent.Day switch
        {
            < 20 => new DateTime(curent.AddMonths(-1).Year, curent.AddMonths(-1).Month, 20),
            _ => new DateTime(curent.Year, curent.Month, 20)
        };

        DateTime PayedDate = new(DateTime.Now.Year, DateTime.Now.Month, 1);
        var result = unitOfWork.Repository<CollectorVillage>().Entities
            .Include(x => x.Employee)
            .Include(x => x.Village)
            .Join(unitOfWork.Repository<Customer>().Entities,
            x => x.VillageId,
            x => x.VillageId,
            (v, c) => new
            {
                CustomerId = c.Id,
                v.VillageId,
                CollectorName = v.Employee!.Name,
                CollectorId = v.CollectorId,
            })
            .Join(unitOfWork.Repository<InstallmentedSaleOrder>().Entities
            .Include(x => x.OrderDetails)
            .Where(x => x.OrderDate < payedDateCondesion
            && !(x.IsReturned || x.IsDeleted))
            .SelectMany(x => x.OrderDetails
            .Where(x => !(x.IsReturned || x.IsDeleted))
            .DefaultIfEmpty()
            , (iso, od) => new
            {
                iso.CustomerId,
                ItemsCount = od!.Quantity
            }),
            x => x.CustomerId,
            x => x.CustomerId, (v, s) => new
            {
                v.CollectorId,
                v.CustomerId,
                v.CollectorName,
                s.ItemsCount,
            })
            .Join(unitOfWork.Repository<CustomerInstallment>().Entities
            .Where(x => !(x.IsFinished || x.IsDeleted)),
            x => x.CustomerId,
            x => x.CustomerId,
            (v, c) => new
            {
                v.CollectorId,
                v.CollectorName,
                v.ItemsCount,
                HaveToPay = c.InstalmentValue,
            })
            .GroupBy(x => new { x.CollectorName, x.CollectorId })
            .Select(x => new CollectorItemsPivot
            {
                CollectorId = x.Key.CollectorId,
                CollectorName = x.Key.CollectorName,
                ProductsCount = x.Sum(s => s.ItemsCount),
                TotalValue = x.Sum(s => s.HaveToPay),
            })
            .DefaultIfEmpty()
            .ToList();

        var collection = unitOfWork.Repository<Installment>().Entities
            .Where(x => x.PayedOn >= payedDateCondesion)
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
            (x, c) => new CollectorItemsPivot
            {
                CollectorId = x.res!.CollectorId,
                CollectorName = x.res.CollectorName,
                ProductsCount = x.res.ProductsCount,
                TotalValue = x.res.TotalValue,
                TotalPayed = c != null ? c.TotalPayed : 0
            })
            .ToList();
        return await Result<List<CollectorItemsPivot>>.SuccessAsync(final);
    }
}
