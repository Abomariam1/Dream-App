using MediatR;
using Microsoft.EntityFrameworkCore;
using Zamzam.Application.DTOs.V2.Customers;
using Zamzam.Application.Interfaces.Repositories;
using Zamzam.Shared;

namespace Zamzam.Application.Features.V2.CollectorVillages.Queries;
// Have to revesun the logic of this query to get the correct result, and also to make it more efficient by using the right joins and filters
public record CollectorCustomersDistributionQuery(Guid CollectorId) : IRequest<Result<List<CollectorCustomerDistributionDto>>>;

public class CollectorCustomersDistributionQuertHandler(IZamzamDb context) : IRequestHandler<CollectorCustomersDistributionQuery, Result<List<CollectorCustomerDistributionDto>>>
{
    public async Task<Result<List<CollectorCustomerDistributionDto>>> Handle(CollectorCustomersDistributionQuery request, CancellationToken cancellationToken)
    {
        var current = DateTime.Now;
        DateTime fromDate = new(current.AddMonths(-1).Year, current.AddMonths(-1).Month, 23);
        DateTime toDate = new(current.Year, current.Month, 22);

        var result = context.CustomerInstallments
            .Include(x => x.Customer)
            .Where(x => x.StartDate >= fromDate && x.StartDate <= toDate)
            .Join(context.CollectorVillages
            .Include(x => x.Village)
            .Where(x => x.CollectorId == request.CollectorId),
            x => x.Customer!.VillageId,
            x => x.VillageId,
            (inst, cv) => new CollectorCustomerDistributionDto
            {
                CustomerId = inst.CustomerId,
                CustomerName = inst.Customer!.Name,
                CustomerAddress = inst.Customer.Address1 ?? "",
                CustomerPhone = inst.Customer.Phone1 ?? "",
                Balance = inst.Balance,
                LastPayment = inst.LastPayment,
                VillageName = cv.Village!.ArabicName
            })
            .ToList();

        return await Result<List<CollectorCustomerDistributionDto>>.SuccessAsync(result);
    }
}

