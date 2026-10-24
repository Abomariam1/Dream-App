using MediatR;
using Zamzam.Application.DTOs.V2.CityDTOs;
using Zamzam.Application.Interfaces.Repositories;
using Zamzam.Domain.V2.Entites;
using Zamzam.Shared;

namespace Zamzam.Application.Features.V2.Cities.Queries;

public record GetAllCitiesByGovernorateId(Guid GovernorateId) : IRequest<Result<List<CityDto>>>;

internal class GetAllCitiesByGovernorateIdHandler(IZamzamDb context) : IRequestHandler<GetAllCitiesByGovernorateId, Result<List<CityDto>>>
{
    public async Task<Result<List<CityDto>>> Handle(GetAllCitiesByGovernorateId request, CancellationToken cancellationToken)
    {
        List<City>? cities = [.. context.Cities.Where(x => x.GovernorateId == request.GovernorateId)];
        List<CityDto>? citiesDto = cities.ConvertAll(x => (CityDto)x);
        return await Result<List<CityDto>>.SuccessAsync(citiesDto);

    }
}

