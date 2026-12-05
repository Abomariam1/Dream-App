using Dream.Application.DTOs.V1;
using Dream.Application.Interfaces.Repositories;
using Dream.Domain.V1.Entites;
using Dream.Shared;
using MediatR;

namespace Dream.Application.Features.V1.Cities.Queries;

public record GetAllCitiesByGovernorateId(Guid GovernorateId) : IRequest<Result<List<CityDto>>>;

internal class GetAllCitiesByGovernorateIdHandler(IUnitOfWork unitOfWork) : IRequestHandler<GetAllCitiesByGovernorateId, Result<List<CityDto>>>
{
    public async Task<Result<List<CityDto>>> Handle(GetAllCitiesByGovernorateId request, CancellationToken cancellationToken)
    {
        List<City>? cities = [.. unitOfWork.Repository<City>().Entities.Where(x => x.GovernorateId == request.GovernorateId)];
        List<CityDto>? citiesDto = cities.ConvertAll(x => (CityDto)x);
        return await Result<List<CityDto>>.SuccessAsync(citiesDto);

    }
}

