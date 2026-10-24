using MediatR;
using Microsoft.EntityFrameworkCore;
using Zamzam.Application.DTOs.V1;
using Zamzam.Application.Interfaces.Repositories;
using Zamzam.Domain.V1.Entites;
using Zamzam.Shared;

namespace Zamzam.Application.Features.V1.Cities.Queries.GettAll;

public record CityGetAllQuery : IRequest<Result<List<CityDto>>>;

internal class CityGetAllQueryHandler(IUnitOfWork unitOfWork) : IRequestHandler<CityGetAllQuery, Result<List<CityDto>>>
{
    public async Task<Result<List<CityDto>>> Handle(CityGetAllQuery request, CancellationToken cancellationToken)
    {
        List<City>? cities = await unitOfWork.Repository<City>().Entities
            .Include(x => x.Villages)
            .Include(x => x.Governorate)
            .ToListAsync(cancellationToken);
        List<CityDto>? citiesDto = cities?.ConvertAll(x => (CityDto)x) ?? [];
        return await Result<List<CityDto>>.SuccessAsync(citiesDto);
    }
}

