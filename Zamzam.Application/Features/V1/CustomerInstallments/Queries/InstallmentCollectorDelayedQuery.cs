using Dream.Application.DTOs.V1.Installments;
using Dream.Application.Interfaces.Repositories;
using Dream.Domain.V1.Entites;
using Dream.Shared;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Dream.Application.Features.V1.CustomerInstallments.Queries;

public record InstallmentCollectorDelayedQuery(Guid CollectorId) : IRequest<Result<List<InstallmentCollectorDelayQuery>>>;

internal class InstallmentCollectorDelayedQueryHandler(IUnitOfWork unitOfWork) : IRequestHandler<InstallmentCollectorDelayedQuery, Result<List<InstallmentCollectorDelayQuery>>>
{
    public async Task<Result<List<InstallmentCollectorDelayQuery>>> Handle(InstallmentCollectorDelayedQuery request, CancellationToken cancellationToken)
    {
        var curent = DateTime.Today;

        var delayedDate = curent.Day switch
        {
            <= 17 => new DateTime(curent.AddMonths(-1).Year, curent.AddMonths(-1).Month, 10),
            _ => new DateTime(curent.Year, curent.Month, 10)
        };

        var delayed = await (unitOfWork.Repository<CustomerInstallment>().Entities
            .AsNoTracking()
            .Include(x => x.ProductInstallments)
            .Include(c => c.Customer)
            .Where(x => x.Balance > 0m)
            .Where(x => x.LastPayment < delayedDate)
            .Join(unitOfWork.Repository<CollectorVillage>().Entities
            .Where(x => x.CollectorId == request.CollectorId),
                  inst => inst.Customer!.VillageId,
                  cv => cv.VillageId,
                  (inst, cv) => new { inst, cv }))
            .Select(x => new InstallmentCollectorDelayQuery
            {
                CustomerInstallmentsId = x.inst.Id,
                CustomerId = x.inst.CustomerId,
                CustomerName = x.inst.Customer!.Name,
                Phone = $"{x.inst.Customer.Phone1}",
                Address = $"{x.inst.Customer.Address1}",
                Balance = x.inst.Balance,
                InstalmentValue = x.inst.InstalmentValue,
                Payed = x.inst.ProductInstallments == null
                    ? 0m
                    : x.inst.ProductInstallments.Where(p => p.PayedOn < delayedDate).Sum(p => p.Installments.Sum(i => i.Value)),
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

