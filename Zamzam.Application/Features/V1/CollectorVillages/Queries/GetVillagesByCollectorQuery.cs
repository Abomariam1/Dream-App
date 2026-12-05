using Dream.Application.DTOs.V1;
using Dream.Application.Interfaces.Repositories;
using Dream.Domain.V1.Entites;
using Dream.Shared;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Dream.Application.Features.V1.CollectorVillages.Queries;

public record GetVillagesByCollectorQuery(Guid CollectorId) : IRequest<Result<List<CollectorVillageResponse>>>;

internal class GetVillagesByCollectorQueryHandler(IUnitOfWork unitOfWork) : IRequestHandler<GetVillagesByCollectorQuery, Result<List<CollectorVillageResponse>>>
{
    public async Task<Result<List<CollectorVillageResponse>>> Handle(GetVillagesByCollectorQuery request, CancellationToken cancellationToken)
    {
        List<CollectorVillageResponse>? list = [.. unitOfWork.Repository<CollectorVillage>().Entities
            .Include(x => x.Employee)
            .Include(x => x.Village)
            .Where(x => x.CollectorId == request.CollectorId)
            .Select(x => new CollectorVillageResponse()
            {
                CollectorId = x.CollectorId,
                CollectorName = x.Employee!.Name,
                VillageId = x.VillageId,
                VillageName = x.Village!.ArabicName
            })];
        return await Result<List<CollectorVillageResponse>>.SuccessAsync(list);
    }
}

