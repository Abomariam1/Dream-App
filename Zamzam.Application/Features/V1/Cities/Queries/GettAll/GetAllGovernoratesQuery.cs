using MediatR;
using Microsoft.EntityFrameworkCore;
using Dream.Application.DTOs.V1;
using Dream.Application.Interfaces.Repositories;
using Dream.Domain.V1.Entites;
using Dream.Shared;

namespace Dream.Application.Features.V1.Cities.Queries.GettAll;

public record GetAllGovernoratesQuery : IRequest<Result<List<GovernorateDto>>>;

internal class GetAllGovernoratesQueryHandler(IUnitOfWork unitOfWork) : IRequestHandler<GetAllGovernoratesQuery, Result<List<GovernorateDto>>>
{
    public async Task<Result<List<GovernorateDto>>> Handle(GetAllGovernoratesQuery request, CancellationToken cancellationToken)
    {
        List<Governorate>? governorates = await unitOfWork.Repository<Governorate>().Entities.ToListAsync(cancellationToken);
        List<GovernorateDto>? Dto = governorates.ConvertAll(x => (GovernorateDto)x) ?? [];
        return await Result<List<GovernorateDto>>.SuccessAsync(Dto);
    }
}

