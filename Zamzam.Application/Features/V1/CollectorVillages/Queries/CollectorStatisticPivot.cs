using MediatR;
using Microsoft.EntityFrameworkCore;
using Zamzam.Application.DTOs.V1.Pivots;
using Zamzam.Application.Interfaces.Repositories;
using Zamzam.Domain.V1.Entites;
using Zamzam.Shared;

namespace Zamzam.Application.Features.V1.CollectorVillages.Queries;

public record CollectorStatisticPivot(int CollectorId) : IRequest<Result<List<CollectorStatisticDto>>>;

public class CollectorStatisticPivotHandler(IUnitOfWork unitOfWork) : IRequestHandler<CollectorStatisticPivot, Result<List<CollectorStatisticDto>>>
{
    public async Task<Result<List<CollectorStatisticDto>>> Handle(CollectorStatisticPivot request, CancellationToken cancellationToken)
    {
        DateTime current = new(DateTime.Now.Year, DateTime.Now.Month, 1);
        DateTime currentCondition = new(current.AddMonths(-1).Year, current.AddMonths(-1).Month, 23);
        var collection = unitOfWork.Repository<CollectorVillage>().Entities
            .Include(x => x.Village)
            .Where(x => x.CollectorId == request.CollectorId)

            .Join(unitOfWork.Repository<InstallmentedSaleOrder>().Entities
            .Include(x => x.Customer)
            .Where(x => x.OrderDate < currentCondition),
            x => x.VillageId,
            x => x.Customer!.VillageId,
            (v, c) => new
            {
                v.VillageId,
                VillageName = v.Village!.ArabicName,
                OrderId = c.Id,
                c.CustomerId,
            })
            .GroupJoin(unitOfWork.Repository<OrderDetail>().Entities
            .Where(x => !(x.IsReturned || x.IsDeleted)),
            x => x.OrderId,
            x => x.OrderId,
            (inst, od) => new
            {
                order = inst,
                Det = od,
            })
            .SelectMany(x => x.Det.DefaultIfEmpty(),
            (order, detail) => new
            {
                order.order.VillageId,
                order.order.VillageName,
                order.order.CustomerId,
                ItemCount = detail != null ? detail.Quantity : 0
            })
            .Join(unitOfWork.Repository<CustomerInstallment>().Entities
            .Where(x => !(x.IsDeleted || x.IsFinished)),
            x => x.CustomerId,
            x => x.CustomerId,
            (order, cust) => new
            {
                order.VillageId,
                order.VillageName,
                cust.Id,
                order.ItemCount,
                cust.InstalmentValue,
            })
            .ToList();

        var result = unitOfWork.Repository<Installment>().Entities
            .Where(x => x.PayedOn >= current)
            .GroupBy(x => new { x.EmployeeId, x.CustomerInstallmentId })
            .Select(x => new
            {
                CollectorId = x.Key.EmployeeId,
                installmentId = x.Key.CustomerInstallmentId,
                TotalPayed = x.Sum(x => x.Value)
            });

        var final = collection
            .GroupJoin(result,
            x => x.Id,
            x => x.installmentId,
            (col, res) => new
            {
                Col = col,
                Res = res
            })
            .GroupBy(x =>
            new { x.Col.VillageId, x.Col.VillageName })
            .Select(x => new CollectorStatisticDto
            {
                VillageId = x.Key.VillageId,
                VillageName = x.Key.VillageName,
                ItemsCount = x.Sum(x => x.Col.ItemCount),
                ToBeCollecting = x.Sum(x => x.Col.InstalmentValue),
                Collected = x.Sum(x =>
                x.Res.Sum(x => x.TotalPayed))
            }).ToList();

        return await Result<List<CollectorStatisticDto>>.SuccessAsync(final);

    }
}

//var collectors = unitOfWork.Repository<CustomerInstallment>().Entities
//        .Include(x => x.Installments)
//        .Where(x => x.Balance > 0 || x.LastPayment >= new DateTime(current.Year, current.Month, 1))
//        .SelectMany(i => i.Installments!
//        .Where(x => x.PayedOn >= new DateTime(current.Year, current.Month, 1))
//        .DefaultIfEmpty(),
//        (ins, i) => new
//        {
//            ins.CustomerId,
//            ins.InstalmentValue,
//            i.Balance
//        })
//        .Join(unitOfWork.Repository<InstallmentedSaleOrder>().Entities
//        .Include(c => c._customer)
//        .ThenInclude(v => v.Village)
//        .Include(o => o._orderDetails)
//        .Where(x => x.OrderDate < new DateTime(current.Year, current.Month - 1, 23))
//        .SelectMany(o => o._orderDetails
//        .Where(x => !x.IsReturned), (ins, od) => new
//        {
//            ins.CustomerId,
//            ins._customer!.VillageId,
//            ins._customer.Village!.ArabicName,
//            od.ItemId,
//            Quntity = od.Quantity
//        }),
//        d => d.CustomerId,
//        f => f.CustomerId,
//        (ci, io) => new
//        {
//            Villageid = io.VillageId,
//            VillageName = io.ArabicName,
//            Quanity = io.Quntity,
//            InstallmentValue = ci.InstalmentValue,
//            Collected = ci.Balance
//        })
//        .Join(unitOfWork.Repository<CollectorVillage>().Entities
//        .Include(c => c.Employee)
//        .Include(v => v.Village)
//        .Where(x => x.CollectorId == request.CollectorId),
//        x => x.Villageid,
//        cv => cv.VillageId,
//        (qu, cv) => new
//        {
//            qu.Villageid,
//            qu.VillageName,
//            Quentity = qu.Quanity,
//            Balance = qu.InstallmentValue,
//            Collected = qu.Collected,
//        })
//        .GroupBy(g => new
//        {
//            g.Villageid,
//            g.VillageName,
//        })
//        .Select(s => new CollectorStatisticDto
//        {
//            VillageId = s.Key.Villageid,
//            VillageName = s.Key.VillageName,
//            ProductsCount = s.Sum(c => c.Quentity),
//            ToBeCollecting = s.Sum(d => d.Balance),
//            Collected = s.Sum(d => d.Collected)
//        })
//        .ToList();



//var result = unitOfWork.Repository<CollectorVillage>().Entities
//    .Include(x => x.Village)
//    .Where(x => x.CollectorId == request.CollectorId)

//    .Join(unitOfWork.Repository<InstallmentedSaleOrder>().Entities
//    .Include(x => x._orderDetails)
//    .Include(x => x._customer)
//    .Where(x => x.OrderDate < new DateTime(current.Year, current.Month - 1, 23)
//    && !(x.IsReturned || x.IsDeleted))
//    .SelectMany(x => x._orderDetails
//    .Where(x => !(x.IsReturned || x.IsDeleted)),
//    (ins, od) => new
//    {
//        ins.CustomerId,
//        ins._customer.VillageId,
//        od.Quantity,

//    }),
//    x => x.VillageId,
//    x => x.VillageId,
//    (v, i) => new
//    {
//        VillageName = v.Village.ArabicName,
//        i.CustomerId,
//        i.Quantity
//    })

//    .Join(unitOfWork.Repository<CustomerInstallment>().Entities
//    .Include(x => x.Installments)
//    .Where(x => !(x.IsFinished || x.IsDeleted)
//    //|| x.LastPayment >= new DateTime(current.Year, current.Month, 1)
//    )
//    .SelectMany(x => x.Installments
//    .Where(x => x.PayedOn >= new DateTime(current.Year, current.Month, 1))
//    .DefaultIfEmpty()
//    ,
//    (ci, ins) => new
//    {
//        ci.CustomerId,
//        ci.InstalmentValue,
//        ins.Balance
//    }),
//    x => x.CustomerId,
//    x => x.CustomerId,
//    (si, ci) => new
//    {
//        si.VillageName,
//        si.Quantity,
//        ci.InstalmentValue,
//        ci.Balance
//    })
//    .GroupBy(x => x.VillageName)
//    .Select(x => new CollectorStatisticDto
//    {
//        VillageName = x.Key,
//        ProductsCount = x.Sum(x => x.Quantity),
//        ToBeCollecting = x.Sum(x => x.InstalmentValue),
//        Collected = x.Sum(x => x.Balance)
//    })
//    .ToList();