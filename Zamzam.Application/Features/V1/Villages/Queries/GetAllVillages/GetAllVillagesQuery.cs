using MediatR;
using Microsoft.EntityFrameworkCore;
using Dream.Application.DTOs.V1;
using Dream.Application.Interfaces.Repositories;
using Dream.Domain.V1.Entites;
using Dream.Shared;

namespace Dream.Application.Features.V1.Villages.Queries.GetAllVillages;

public record GetAllVillagesQuery : IRequest<Result<List<VillageDto>>>;

internal class GetAllVillagesQueryHandler(IUnitOfWork unitOfWork) : IRequestHandler<GetAllVillagesQuery, Result<List<VillageDto>>>
{
    public async Task<Result<List<VillageDto>>> Handle(GetAllVillagesQuery query, CancellationToken cancellationToken)
    {
        List<Village>? areas = await unitOfWork.Repository<Village>().Entities
            .Where(x => x.IsDeleted != true)
            .ToListAsync(cancellationToken);
        List<VillageDto>? result = [];
        result = [.. areas.ConvertAll(x => (VillageDto)x)];

        return await Result<List<VillageDto>>.SuccessAsync(result);
    }
}
