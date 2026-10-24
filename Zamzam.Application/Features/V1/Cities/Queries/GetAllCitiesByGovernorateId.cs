using MediatR;
using Zamzam.Application.DTOs.V1;
using Zamzam.Application.Interfaces.Repositories;
using Zamzam.Domain.V1.Entites;
using Zamzam.Shared;

namespace Zamzam.Application.Features.V1.Cities.Queries;

public record GetAllCitiesByGovernorateId(int GovernorateId) : IRequest<Result<List<CityDto>>>;

internal class GetAllCitiesByGovernorateIdHandler(IUnitOfWork unitOfWork) : IRequestHandler<GetAllCitiesByGovernorateId, Result<List<CityDto>>>
{
    public async Task<Result<List<CityDto>>> Handle(GetAllCitiesByGovernorateId request, CancellationToken cancellationToken)
    {
        List<City>? cities = [.. unitOfWork.Repository<City>().Entities.Where(x => x.GovernorateId == request.GovernorateId)];
        List<CityDto>? citiesDto = cities.ConvertAll(x => (CityDto)x);
        return await Result<List<CityDto>>.SuccessAsync(citiesDto);

    }
}

