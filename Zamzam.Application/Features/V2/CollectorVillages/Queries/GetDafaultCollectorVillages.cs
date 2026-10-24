using MediatR;
using Microsoft.EntityFrameworkCore;
using Zamzam.Application.DTOs.V2.CollectorVillages;
using Zamzam.Application.Interfaces.Repositories;
using Zamzam.Shared;

namespace Zamzam.Application.Features.V2.CollectorVillages.Queries;

public record GetDafaultCollectorVillages : IRequest<Result<List<CollectorVillageResponse>>>;

internal class GetDafaultCollectorVillagesHandler(IZamzamDb context) : IRequestHandler<GetDafaultCollectorVillages, Result<List<CollectorVillageResponse>>>
{
    public async Task<Result<List<CollectorVillageResponse>>> Handle(GetDafaultCollectorVillages request, CancellationToken cancellationToken)
    {
        var defaultCollector = context.Employees.FirstOrDefault(x => x.Name == "المحصل الافتراضي");
        var list = context.Villages
            .Include(x => x.Customers)
            .Join(context.CollectorVillages
            .Include(x => x.Employee)
            .Where(x => x.CollectorId == defaultCollector.Id),
            x => x.Id,
            x => x.VillageId,
            (v, c) => new { v, c })
            .Join(context.Customers
            .Include(x => x.Village),
            x => x.v.Id,
            x => x.Id,
            (vc, ct) => new { vc, ct })
            .GroupJoin(context.CustomerInstallments,
            x => x.ct.Id,
            x => x.CustomerId,
            (vcc, ci) => new CollectorVillageResponse
            {
                CollectorId = vcc.vc.c.CollectorId,
                CollectorName = vcc.vc.c.Employee!.Name,
                VillageId = vcc.vc.v.Id,
                VillageName = vcc.vc.v.ArabicName,
                //CustomerCount = vcc.vc.v.Customers.Sum(x => x.Id),
                CustomerCount = vcc.vc.v.Customers.Count(),
                TotalBalance = ci.Sum(x => x.Balance)
            }).ToList();



        //List<CollectorVillageResponse>? list = [.. unitOfWork.Repository<CollectorVillage>().Entities
        //    .Include(x => x.Employee)
        //    .Include(x => x.Village)
        //    .ThenInclude(x => x.Customers)
        //    .Where(x => x.CollectorId == 64)
        //    .Select(x => new CollectorVillageResponse()
        //    {
        //        CollectorId = x.CollectorId,
        //        CollectorName = x.Employee!.Name,
        //        VillageId = x.VillageId,
        //        VillageName = x.Village!.ArabicName,
        //        CustomerCount = x.Village.Customers.Sum(x => x.Id),

        //    })];
        return await Result<List<CollectorVillageResponse>>.SuccessAsync(list);
    }
}

