using MediatR;
using Microsoft.EntityFrameworkCore;
using Zamzam.Application.DTOs.V1.Installments;
using Zamzam.Application.Interfaces.Repositories;
using Zamzam.Domain.V1.Entites;
using Zamzam.Shared;

namespace Zamzam.Application.Features.V1.CustomerInstallments.Queries;

public record AllDelayedInstallmentsQuery : IRequest<Result<IEnumerable<InstallmentCollectorDelayQuery>>>;

public class AllDelayedInstallmentsQueryHandler(IUnitOfWork unitOfWork) : IRequestHandler<AllDelayedInstallmentsQuery, Result<IEnumerable<InstallmentCollectorDelayQuery>>>
{
    public async Task<Result<IEnumerable<InstallmentCollectorDelayQuery>>> Handle(AllDelayedInstallmentsQuery request, CancellationToken cancellationToken)
    {
        var curent = DateTime.Today;

        var delayed = unitOfWork.Repository<CustomerInstallment>().Entities
            .Include(ct => ct.Customer)
            .ThenInclude(x => x!.Village)
            .Where(x => x.Balance > 0)
            .Where(x => x.LastPayment < new DateTime(curent.AddMonths(-1).Year, curent.AddMonths(-1).Month, 23).Date)
            .Join(unitOfWork.Repository<CollectorVillage>().Entities
            .Include(x => x.Employee),
            inst => inst.Customer!.VillageId,
            cv => cv.VillageId,
            (inst, cv) =>
            new InstallmentCollectorDelayQuery
            {
                CustomerInstallmentsId = inst.Id,
                CustomerId = inst.CustomerId,
                CustomerName = inst.Customer!.Name,
                Phone = $"{inst.Customer.Phone1}",
                Address = $"{inst.Customer.Address1}",
                Balance = inst.Balance,
                InstalmentValue = inst.InstalmentValue,
                LastPayment = inst.LastPayment,
                VillageId = cv.VillageId,
                VillageName = cv.Village!.ArabicName,
                Collector = cv.Employee!.Name

            });

        return await Result<IEnumerable<InstallmentCollectorDelayQuery>>.SuccessAsync(delayed);

    }
}
