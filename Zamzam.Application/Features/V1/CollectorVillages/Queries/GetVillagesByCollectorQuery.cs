using MediatR;
using Microsoft.EntityFrameworkCore;
using Zamzam.Application.DTOs.V1;
using Zamzam.Application.Interfaces.Repositories;
using Zamzam.Domain.V1.Entites;
using Zamzam.Shared;

namespace Zamzam.Application.Features.V1.CollectorVillages.Queries;

public record GetVillagesByCollectorQuery(int CollectorId) : IRequest<Result<List<CollectorVillageResponse>>>;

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

