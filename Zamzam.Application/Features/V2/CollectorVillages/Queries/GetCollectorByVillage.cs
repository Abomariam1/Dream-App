using MediatR;
using Zamzam.Application.DTOs.V2.CollectorVillages;
using Zamzam.Application.Interfaces.Repositories;
using Zamzam.Shared;

namespace Zamzam.Application.Features.V2.CollectorVillages.Queries;

public record GetCollectorByVillage(Guid VillageId) : IRequest<Result<CollectorVillageResponse>>;

internal class GetCollectorByVillageHandler(IZamzamDb context) : IRequestHandler<GetCollectorByVillage, Result<CollectorVillageResponse>>
{
    public async Task<Result<CollectorVillageResponse>> Handle(GetCollectorByVillage request, CancellationToken cancellationToken)
    {
        var collector = context.CollectorVillages
            .FirstOrDefault(x => x.VillageId == request.VillageId);
        return await Result<CollectorVillageResponse>.SuccessAsync(new CollectorVillageResponse()
        {
            CollectorId = collector.CollectorId,
            VillageId = collector.VillageId
        });

    }
}

