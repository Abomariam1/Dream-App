using Dream.Application.DTOs.V1.Pivots;
using Dream.Application.Interfaces.Repositories;
using Dream.Domain.V1.Entites;
using Dream.Shared;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Dream.Application.Features.V1.CollectorVillages.Queries;

public record CollectorStatisticPivot(Guid CollectorId) : IRequest<Result<List<CollectorStatisticDto>>>;

public class CollectorStatisticPivotHandler(IUnitOfWork unitOfWork) : IRequestHandler<CollectorStatisticPivot, Result<List<CollectorStatisticDto>>>
{
    public async Task<Result<List<CollectorStatisticDto>>> Handle(CollectorStatisticPivot request, CancellationToken cancellationToken)
    {
        DateTime today = DateTime.Today;

        DateTime StartOrder = today.Day < 20
            ? new DateTime(today.AddMonths(-1).Year, today.AddMonths(-1).Month, 11)
            : new DateTime(today.Year, today.Month, 11);

        DateTime collectionStartDate = today.Day < 20
            ? new DateTime(today.AddMonths(-1).Year, today.AddMonths(-1).Month, 20)
            : new DateTime(today.Year, today.Month, 20);
        DateTime collectionEndExclusive = today.AddDays(1);

        var collection = await unitOfWork.Repository<CollectorVillage>().Entities
            .AsNoTracking()
            .Include(x => x.Village)
            .Where(x => x.CollectorId == request.CollectorId)
            .Join(unitOfWork.Repository<Customer>().Entities.AsNoTracking(),
                village => village.VillageId,
                customer => customer.VillageId,
                (village, customer) => new
                {
                    village.VillageId,
                    VillageName = village.Village!.ArabicName,
                    CustomerId = customer.Id
                })
            .Join(unitOfWork.Repository<InstallmentedSaleOrder>().Entities.AsNoTracking()
                    .Where(x => !(x.IsReturned || x.IsDeleted) &&
                    x.OrderDate < StartOrder),
                customer => customer.CustomerId,
                order => order.CustomerId,
                (customer, order) => new
                {
                    customer.VillageId,
                    customer.VillageName,
                    customer.CustomerId,
                    OrderId = order.Id
                })
            .Join(unitOfWork.Repository<OrderDetail>().Entities.AsNoTracking()
                    .Where(x => !(x.IsReturned || x.IsDeleted)),
                order => order.OrderId,
                detail => detail.OrderId,
                (order, detail) => new
                {
                    order.VillageId,
                    order.VillageName,
                    order.CustomerId,
                    order.OrderId,
                    detail.Quantity
                })
            .Join(unitOfWork.Repository<CustomerInstallment>().Entities.AsNoTracking()
                    .Where(x => !(x.IsDeleted || x.IsFinished || x.Balance <= 0)),
                order => order.CustomerId,
                installment => installment.CustomerId,
                (order, installment) => new
                {
                    order.VillageId,
                    order.VillageName,
                    order.OrderId,
                    order.Quantity,
                    installment.Id,
                    installment.InstalmentValue
                })
            .Join(unitOfWork.Repository<ProductInstallment>().Entities.AsNoTracking(),
                installment => new { CustomerInstallmentId = installment.Id, installment.OrderId },
                productInstallment => new
                {
                    CustomerInstallmentId = productInstallment.CustomerInstallmentId,
                    productInstallment.OrderId
                },
                (installment, productInstallment) => new
                {
                    installment.VillageId,
                    installment.VillageName,
                    installment.Quantity,
                    installment.InstalmentValue,
                    ProductInstallmentId = productInstallment.Id
                })
            .ToListAsync(cancellationToken);

        var paidInstallments = await unitOfWork.Repository<Installment>().Entities
            .AsNoTracking()
            .Where(x => x.EmployeeId == request.CollectorId
                        && x.PayedOn >= collectionStartDate)
            .GroupBy(x => x.ProductInstallmentId)
            .Select(x => new
            {
                ProductInstallmentId = x.Key,
                TotalPaid = x.Sum(x => x.Value)
            })
            .ToListAsync(cancellationToken);

        Dictionary<Guid, decimal> paidByProductInstallment = paidInstallments
            .ToDictionary(x => x.ProductInstallmentId, x => x.TotalPaid);

        var final = collection
            .GroupBy(x => new { x.VillageId, x.VillageName })
            .Select(village => new CollectorStatisticDto
            {
                VillageId = village.Key.VillageId,
                VillageName = village.Key.VillageName,
                ProductsCount = village.Sum(x => x.Quantity),
                ToBeCollecting = village.Sum(x => x.InstalmentValue),
                Collected = village.Sum(x => paidByProductInstallment.GetValueOrDefault(x.ProductInstallmentId))
            })
            .ToList();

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
//            od.ProductId,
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