using MediatR;
using Microsoft.EntityFrameworkCore;
using Zamzam.Application.DTOs.V2.Lite;
using Zamzam.Application.Interfaces.Repositories;
using Zamzam.Shared;

namespace Zamzam.Application.Features.V2.CollectorVillages.Queries;

public record GetCollectorsDistribution : IRequest<Result<IEnumerable<EmployeeLiteDto>>>;
internal class GetCollectorsDistributionHandler(IZamzamDb context) : IRequestHandler<GetCollectorsDistribution, Result<IEnumerable<EmployeeLiteDto>>>
{
    public async Task<Result<IEnumerable<EmployeeLiteDto>>> Handle(GetCollectorsDistribution request, CancellationToken cancellationToken)
    {
        var current = DateTime.Now;
        DateTime fromDate = new(current.AddMonths(-1).Year, current.AddMonths(-1).Month, 23);
        DateTime toDate = new(current.Year, current.Month, 22);

        var result = context.InstallmentSaleOrders
            .Include(x => x.Customer)
            .Where(x => !x.IsReturned &&
            x.OrderDate >= fromDate && x.OrderDate <= toDate)
            .Join(context.CollectorVillages
            .Include(x => x.Employee),
            x => x.Customer!.VillageId,
            s => s.VillageId,
            (o, c) => new EmployeeLiteDto
            {
                EmployeeId = c.CollectorId,
                EmployeeName = c.Employee!.Name
            })
            .Distinct();

        return await Result<IEnumerable<EmployeeLiteDto>>.SuccessAsync(result);
    }
}

