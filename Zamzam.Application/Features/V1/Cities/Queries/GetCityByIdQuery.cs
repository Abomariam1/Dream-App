using Dream.Application.DTOs.V1;
using Dream.Shared;
using MediatR;

namespace Dream.Application.Features.V1.Cities.Queries;

public record GetCityByIdQuery(Guid CityId) : IRequest<Result<CityDto>>
{

}

