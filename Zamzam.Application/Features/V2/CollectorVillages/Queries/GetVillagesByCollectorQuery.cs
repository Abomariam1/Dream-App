using MediatR;
using Microsoft.EntityFrameworkCore;
using Dream.Application.DTOs.V2.CollectorVillages;
using Dream.Application.Interfaces.Repositories;
using Dream.Shared;

namespace Dream.Application.Features.V2.CollectorVillages.Queries;

public record GetVillagesByCollectorQuery(Guid CollectorId) : IRequest<Result<List<CollectorVillageResponse>>>;

internal class GetVillagesByCollectorQueryHandler(IZamzamDb context) : IRequestHandler<GetVillagesByCollectorQuery, Result<List<CollectorVillageResponse>>>
{
    public async Task<Result<List<CollectorVillageResponse>>> Handle(GetVillagesByCollectorQuery request, CancellationToken cancellationToken)
    {
        List<CollectorVillageResponse>? list = [.. context.CollectorVillages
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

