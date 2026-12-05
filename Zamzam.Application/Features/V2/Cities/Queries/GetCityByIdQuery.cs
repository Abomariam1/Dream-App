using MediatR;
using Dream.Application.DTOs.V2.CityDTOs;
using Dream.Shared;

namespace Dream.Application.Features.V2.Cities.Queries;

public record GetCityByIdQuery(int CityId) : IRequest<Result<CityDto>>
{

}

