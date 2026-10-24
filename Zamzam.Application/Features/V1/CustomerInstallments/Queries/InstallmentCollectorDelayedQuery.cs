using MediatR;
using Microsoft.EntityFrameworkCore;
using Zamzam.Application.DTOs.V1.Installments;
using Zamzam.Application.Interfaces.Repositories;
using Zamzam.Domain.V1.Entites;
using Zamzam.Shared;

namespace Zamzam.Application.Features.V1.CustomerInstallments.Queries;

public record InstallmentCollectorDelayedQuery(int CollectorId) : IRequest<Result<List<InstallmentCollectorDelayQuery>>>;

internal class InstallmentCollectorDelayedQueryHandler(IUnitOfWork unitOfWork) : IRequestHandler<InstallmentCollectorDelayedQuery, Result<List<InstallmentCollectorDelayQuery>>>
{
    public async Task<Result<List<InstallmentCollectorDelayQuery>>> Handle(InstallmentCollectorDelayedQuery request, CancellationToken cancellationToken)
    {
        var curent = DateTime.Today;
        var delayedDate = new DateTime(curent.AddMonths(-1).Year, curent.AddMonths(-1).Month, 23);

        var collectorVillages = unitOfWork.Repository<CollectorVillage>().Entities
            .Where(x => x.CollectorId == request.CollectorId);

        var firstOfMonth = new DateTime(curent.Year, curent.Month, 1);

        var delayed = await (unitOfWork.Repository<CustomerInstallment>().Entities
            .AsNoTracking()
            .Include(x => x.Installments)
            .Include(c => c.Customer)
            .Join(collectorVillages,
                  inst => inst.Customer!.VillageId,
                  cv => cv.VillageId,
                  (inst, cv) => new { inst, cv }))
            .Where(x => x.inst.Balance > 0m)
            .Where(x => (int)x.inst.InstalmentValue > (int)x.inst.Installments!.Where(x => x.PayedOn >= firstOfMonth)
            .Sum(x => x.Value) ||
            x.inst.LastPayment < delayedDate)


            .Select(x => new InstallmentCollectorDelayQuery
            {
                CustomerInstallmentsId = x.inst.Id,
                CustomerId = x.inst.CustomerId,
                CustomerName = x.inst.Customer!.Name,
                Phone = $"{x.inst.Customer.Phone1}",
                Address = $"{x.inst.Customer.Address1}",
                Balance = x.inst.Balance,
                InstalmentValue = x.inst.InstalmentValue,
                Payed = x.inst.Installments == null
                    ? 0m
                    : x.inst.Installments.Where(p => p.PayedOn >= firstOfMonth).Sum(p => p.Value),
                LastPayment = x.inst.LastPayment,
                VillageId = x.cv.VillageId,
                VillageName = x.cv.Village!.ArabicName,
            })
            .OrderBy(c => c.VillageName)
            .ThenBy(c => c.LastPayment)
            .ToListAsync(cancellationToken);

        return await Result<List<InstallmentCollectorDelayQuery>>.SuccessAsync(delayed);
    }
}

