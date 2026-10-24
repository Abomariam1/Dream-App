using MediatR;
using Zamzam.Application.DTOs.V1;
using Zamzam.Application.Interfaces.Repositories;
using Zamzam.Domain.V1.Entites;
using Zamzam.Shared;

namespace Zamzam.Application.Features.V1.CollectorVillages.Queries;

public record GetCollectorByVillage(int VillageId) : IRequest<Result<CollectorVillageResponse>>;

internal class GetCollectorByVillageHandler(IUnitOfWork unitOfWork) : IRequestHandler<GetCollectorByVillage, Result<CollectorVillageResponse>>
{
    public async Task<Result<CollectorVillageResponse>> Handle(GetCollectorByVillage request, CancellationToken cancellationToken)
    {
        var collectors = unitOfWork.Repository<CollectorVillage>().Entities
            .Where(x => x.VillageId == request.VillageId);
        if(!collectors.Any())
            return await Result<CollectorVillageResponse>.FailureAsync("لم يتم العثور على المحصل");
        CollectorVillage collector = new();
        if(collectors.Count() == 1)
            collector = collectors.First();
        return await Result<CollectorVillageResponse>.SuccessAsync(new CollectorVillageResponse()
        {
            CollectorId = collector.CollectorId,
            VillageId = collector.VillageId
        });

    }
}

