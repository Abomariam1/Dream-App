using MediatR;
using Microsoft.EntityFrameworkCore;
using Dream.Application.DTOs.V1;
using Dream.Application.Interfaces.Repositories;
using Dream.Domain.V1.Entites;
using Dream.Shared;

namespace Dream.Application.Features.V1.Villages.Queries.GetAllVillages;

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

