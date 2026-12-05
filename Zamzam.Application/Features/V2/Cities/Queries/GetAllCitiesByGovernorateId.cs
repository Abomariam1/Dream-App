using MediatR;
using Dream.Application.DTOs.V2.CityDTOs;
using Dream.Application.Interfaces.Repositories;
using Dream.Domain.V2.Entites;
using Dream.Shared;

namespace Dream.Application.Features.V2.Cities.Queries;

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

