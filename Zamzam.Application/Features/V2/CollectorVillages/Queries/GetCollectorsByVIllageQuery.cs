using MediatR;
using Microsoft.EntityFrameworkCore;
using Zamzam.Application.DTOs.V2.Lite;
using Zamzam.Application.Interfaces.Repositories;
using Zamzam.Shared;

namespace Zamzam.Application.Features.V2.CollectorVillages.Queries;

public record GetCollectorsByVIllageQuery(Guid VillageId) : IRequest<Result<List<EmployeeLiteDto>>>;

internal class GetCollectorsByVIllageQueryHandler(IZamzamDb context
    ) : IRequestHandler<GetCollectorsByVIllageQuery, Result<List<EmployeeLiteDto>>>
{
    public async Task<Result<List<EmployeeLiteDto>>> Handle(GetCollectorsByVIllageQuery request, CancellationToken cancellationToken)
    {
        List<EmployeeLiteDto>? collectors = [.. context.CollectorVillages
            .Include(x => x.Employee)
            .Where(x => x.VillageId == request.VillageId)
            .Select(x => new EmployeeLiteDto()
            {
                EmployeeId = x.CollectorId,
                EmployeeName = x.Employee != null ? x.Employee.Name : ""
            })];
        return await Result<List<EmployeeLiteDto>>.SuccessAsync(collectors);
    }
}
