using MediatR;
using Microsoft.EntityFrameworkCore;
using Zamzam.Application.Interfaces.Repositories;
using Zamzam.Domain.V1.Entites;
using Zamzam.Shared;

namespace Zamzam.Application.Features.V1.CollectorVillages.Commands.Seeding;

public record AddAllVillageToDefaultCollectorCommand : IRequest<Result<int>>;

internal class AddAllVillageToDefaultCollectorCommandHandler(IUnitOfWork unitOfWork) : IRequestHandler<AddAllVillageToDefaultCollectorCommand, Result<int>>
{
    public async Task<Result<int>> Handle(AddAllVillageToDefaultCollectorCommand request, CancellationToken cancellationToken)
    {
        List<int>? villages = await unitOfWork.Repository<Village>().Entities
            .Where(x => !x.IsDeleted)
            .Select(e => e.Id).ToListAsync(cancellationToken: cancellationToken);
        if(villages.Count != 0)
        {
            foreach(var village in villages)
            {
                CollectorVillage collectorVillage = new()
                {
                    CollectorId = 64,
                    VillageId = village,
                    CreatedBy = "Mostafa"
                };
                var added = await unitOfWork.Repository<CollectorVillage>().AddAsync(collectorVillage);
            }
        }
        int count = await unitOfWork.Save(cancellationToken: cancellationToken);
        return await Result<int>.SuccessAsync(count);
    }
}


