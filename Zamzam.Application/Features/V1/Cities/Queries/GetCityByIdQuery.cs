using MediatR;
using Zamzam.Application.DTOs.V1;
using Zamzam.Shared;

namespace Zamzam.Application.Features.V1.Cities.Queries;

public record GetCityByIdQuery(int CityId) : IRequest<Result<CityDto>>
{

}

