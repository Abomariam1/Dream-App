using MediatR;
using Microsoft.EntityFrameworkCore;
using Zamzam.Application.DTOs.V1;
using Zamzam.Application.Interfaces.Repositories;
using Zamzam.Domain.V1.Entites;
using Zamzam.Shared;

namespace Zamzam.Application.Features.V1.Villages.Queries.GetAllVillages;

public record GetAllVillageLiteQuery : IRequest<Result<List<VillageLiteDto>>>;

internal class GetAllVillageLiteQueryHandler(IUnitOfWork unitOfWork) : IRequestHandler<GetAllVillageLiteQuery, Result<List<VillageLiteDto>>>
{
    public async Task<Result<List<VillageLiteDto>>> Handle(GetAllVillageLiteQuery request, CancellationToken cancellationToken)
    {
        List<VillageLiteDto>? areas = await unitOfWork.Repository<Village>().Entities
            .Where(x => !x.IsDeleted)
            .Select(x => new VillageLiteDto() { VillageId = x.Id, VillageName = x.ArabicName, CityId = x.CityId })
            .ToListAsync(cancellationToken);

        return await Result<List<VillageLiteDto>>.SuccessAsync(areas);

    }
}

