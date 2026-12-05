using MediatR;
using Dream.Application.DTOs.V1;
using Dream.Application.Interfaces.Repositories;
using Dream.Domain.V1.Entites;
using Dream.Shared;

namespace Dream.Application.Features.V1.Maintainences.Queries.Common;

public record GetMaintenanceVillagesQuery : IRequest<Result<List<VillageLiteDto>>>;

internal class GetMaintenanceVillagesQueryHandler(IUnitOfWork unitOfWork) : IRequestHandler<GetMaintenanceVillagesQuery, Result<List<VillageLiteDto>>>
{
    public async Task<Result<List<VillageLiteDto>>> Handle(GetMaintenanceVillagesQuery request, CancellationToken cancellationToken)
    {
        var villages =

            unitOfWork.Repository<Village>().Entities
            .Where(x => !x.IsDeleted)
            .Join(unitOfWork.Repository<Customer>().Entities
            .Where(x => !x.IsDeleted && !x.IsBlackList)
            , x => x.Id,
            x => x.VillageId,
            (vil, cust) => new
            {
                CustomerId = cust.Id,
                vil
            })
            .Join(unitOfWork.Repository<Maintenance>().Entities,
            x => x.CustomerId,
            x => x.CustomerId,
            (vil, main) => new VillageLiteDto
            {
                VillageId = vil.vil.Id,
                VillageName = vil.vil.ArabicName,
                CityId = vil.vil.CityId,
            })
            .Distinct()
            .ToList();
        return await Result<List<VillageLiteDto>>.SuccessAsync(villages);
    }
}

