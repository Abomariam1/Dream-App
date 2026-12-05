using Dream.Application.DTOs.V1;
using Dream.Application.Interfaces.Repositories;
using Dream.Domain.V1.Entites;
using Dream.Shared;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Dream.Application.Features.V1.Villages.Queries.GetAllVillages;

public record GetAllVillagesByCityQuery(Guid Id) : IRequest<Result<List<VillageDto>>>;

internal class GetAllVillagesByCityQueryHandler(IUnitOfWork unitOfWork) : IRequestHandler<GetAllVillagesByCityQuery, Result<List<VillageDto>>>
{
    public async Task<Result<List<VillageDto>>> Handle(GetAllVillagesByCityQuery query, CancellationToken cancellationToken)
    {
        List<Village>? list = await unitOfWork.Repository<Village>().Entities
            .Where(x => x.IsDeleted == false && x.CityId == query.Id)
            .ToListAsync(cancellationToken);

        List<VillageDto>? result = [.. list.ConvertAll(x => (VillageDto)x)];

        return await Result<List<VillageDto>>.SuccessAsync(result);
    }
}

