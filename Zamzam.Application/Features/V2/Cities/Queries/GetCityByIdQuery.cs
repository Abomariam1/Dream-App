using MediatR;
using Zamzam.Application.DTOs.V2.CityDTOs;
using Zamzam.Shared;

namespace Zamzam.Application.Features.V2.Cities.Queries;

public record GetCityByIdQuery(int CityId) : IRequest<Result<CityDto>>
{

}

