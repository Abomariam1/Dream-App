using Dream.Application.DTOs.V1.Lite;
using Dream.Application.Interfaces.Repositories;
using Dream.Domain.V1.Entites;
using Dream.Shared;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Dream.Application.Features.V1.CollectorVillages.Queries;

public record GetCollectorsByVIllageQuery(Guid VillageId) : IRequest<Result<List<EmployeeLiteDto>>>;

internal class GetCollectorsByVIllageQueryHandler(IUnitOfWork unitOfWork) : IRequestHandler<GetCollectorsByVIllageQuery, Result<List<EmployeeLiteDto>>>
{
    public async Task<Result<List<EmployeeLiteDto>>> Handle(GetCollectorsByVIllageQuery request, CancellationToken cancellationToken)
    {
        List<EmployeeLiteDto>? collectors = [.. unitOfWork.Repository<CollectorVillage>().Entities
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
