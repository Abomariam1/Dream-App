using MediatR;
using Microsoft.EntityFrameworkCore;
using Zamzam.Application.DTOs.V1;
using Zamzam.Application.Interfaces.Repositories;
using Zamzam.Domain.V1.Entites;
using Zamzam.Shared;

namespace Zamzam.Application.Features.V1.Villages.Queries.GetAllVillages;

public record GetAllVillagesByCityQuery(int id) : IRequest<Result<List<VillageDto>>>;

internal class GetAllVillagesByCityQueryHandler(IUnitOfWork unitOfWork) : IRequestHandler<GetAllVillagesByCityQuery, Result<List<VillageDto>>>
{
    public async Task<Result<List<VillageDto>>> Handle(GetAllVillagesByCityQuery query, CancellationToken cancellationToken)
    {
        List<Village>? list = await unitOfWork.Repository<Village>().Entities
            .Where(x => x.IsDeleted == false && x.CityId == query.id)
            .ToListAsync(cancellationToken);

        List<VillageDto>? result = [.. list.ConvertAll(x => (VillageDto)x)];

        return await Result<List<VillageDto>>.SuccessAsync(result);
    }
}

