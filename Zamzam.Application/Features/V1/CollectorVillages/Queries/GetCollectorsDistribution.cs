using MediatR;
using Microsoft.EntityFrameworkCore;
using Zamzam.Application.DTOs.V1.Lite;
using Zamzam.Application.Interfaces.Repositories;
using Zamzam.Domain.V1.Entites;
using Zamzam.Shared;

namespace Zamzam.Application.Features.V1.CollectorVillages.Queries;

public record GetCollectorsDistribution : IRequest<Result<IEnumerable<EmployeeLiteDto>>>;
internal class GetCollectorsDistributionHandler(IUnitOfWork unitOfWork) : IRequestHandler<GetCollectorsDistribution, Result<IEnumerable<EmployeeLiteDto>>>
{
    public async Task<Result<IEnumerable<EmployeeLiteDto>>> Handle(GetCollectorsDistribution request, CancellationToken cancellationToken)
    {
        var current = DateTime.Now;
        DateTime fromDate = new(current.AddMonths(-1).Year, current.AddMonths(-1).Month, 23);
        DateTime toDate = new(current.Year, current.Month, 22);

        var result = unitOfWork.Repository<InstallmentedSaleOrder>().Entities
            .Include(x => x.Customer)
            .Where(x => !x.IsReturned &&
            x.OrderDate >= fromDate && x.OrderDate <= toDate)
            .Join(unitOfWork.Repository<CollectorVillage>().Entities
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

