using MediatR;
using Microsoft.EntityFrameworkCore;
using Dream.Application.DTOs.V2.CityDTOs;
using Dream.Application.Interfaces.Repositories;
using Dream.Domain.V2.Entites;
using Dream.Shared;

namespace Dream.Application.Features.V2.Cities.Queries.GettAll;

public record CityGetAllQuery : IRequest<Result<List<CityDto>>>;

internal class CityGetAllQueryHandler(IZamzamDb context) : IRequestHandler<CityGetAllQuery, Result<List<CityDto>>>
{
    public async Task<Result<List<CityDto>>> Handle(CityGetAllQuery request, CancellationToken cancellationToken)
    {
        List<City>? cities = await context.Cities
            .Include(x => x.Villages)
            .Include(x => x.Governorate)
            .ToListAsync(cancellationToken);
        List<CityDto>? citiesDto = cities?.ConvertAll(x => (CityDto)x) ?? [];
        return await Result<List<CityDto>>.SuccessAsync(citiesDto);
    }
}

