using Dream.Application.DTOs.V1;
using Dream.Application.Interfaces.Repositories;
using Dream.Domain.V1.Entites;
using Dream.Shared;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Dream.Application.Features.V1.CollectorVillages.Queries;

public record GetDafaultCollectorVillages : IRequest<Result<List<CollectorVillageResponse>>>;

internal class GetDafaultCollectorVillagesHandler(IUnitOfWork unitOfWork) : IRequestHandler<GetDafaultCollectorVillages, Result<List<CollectorVillageResponse>>>
{
    public async Task<Result<List<CollectorVillageResponse>>> Handle(GetDafaultCollectorVillages request, CancellationToken cancellationToken)
    {

        var list = unitOfWork.Repository<CollectorVillage>().Entities
            .Include(x => x.Village)
            .ThenInclude(x => x.Customers)
            .Include(x => x.Employee)
            .Where(x => x.CollectorId == Guid.Parse("01A18DE1-CBAC-7CCD-B849-5A2A13914C10"))
            .Select(x => new CollectorVillageResponse
            {
                CollectorId = x.CollectorId,
                VillageName = x.Village.ArabicName,
                VillageId = x.VillageId,
                CustomerCount = x.Village.Customers.Count,

            })
            .ToList();
        //    .Include(x => x.Customers)
        //    .Join(unitOfWork.Repository<CollectorVillage>().Entities
        //    .Include(x => x.Employee)
        //    .Where(x => x.CollectorId == Guid.Parse("01A18DE1-CBAC-7CCD-B849-5A2A13914C10")),
        //    x => x.Id,
        //    x => x.VillageId,
        //    (v, c) => new { v, c })
        //    .Join(unitOfWork.Repository<Customer>().Entities
        //    .Include(x => x.Village),
        //    x => x.v.Id,
        //    x => x.Id,
        //    (vc, ct) => new { vc, ct })
        //    .GroupJoin(unitOfWork.Repository<CustomerInstallment>().Entities,
        //    x => x.ct.Id,
        //    x => x.CustomerId,
        //    (vcc, ci) => new CollectorVillageResponse
        //    {
        //        CollectorId = vcc.vc.c.CollectorId,
        //        CollectorName = vcc.vc.c.Employee!.Name,
        //        VillageId = vcc.vc.v.Id,
        //        VillageName = vcc.vc.v.ArabicName,
        //        CustomerCount = vcc.vc.v.Customers != null ? vcc.vc.v.Customers.Count() : 0,
        //        TotalBalance = ci.Sum(x => x.Balance)
        //    }).ToList();

        return await Result<List<CollectorVillageResponse>>.SuccessAsync(list);
    }
}

