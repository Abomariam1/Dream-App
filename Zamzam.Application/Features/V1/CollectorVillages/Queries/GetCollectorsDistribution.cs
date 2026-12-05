using MediatR;
using Microsoft.EntityFrameworkCore;
using Dream.Application.DTOs.V1.Lite;
using Dream.Application.Interfaces.Repositories;
using Dream.Domain.V1.Entites;
using Dream.Shared;

namespace Dream.Application.Features.V1.CollectorVillages.Queries;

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

