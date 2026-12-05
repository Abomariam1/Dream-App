using Dream.Application.Interfaces.Repositories;
using Dream.Domain.V1.Entites;
using Dream.Shared;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Dream.Application.Features.V1.CollectorVillages.Commands.Seeding;

public record AddAllVillageToDefaultCollectorCommand(Guid CreatedBy) : IRequest<Result<int>>;

internal class AddAllVillageToDefaultCollectorCommandHandler(IUnitOfWork unitOfWork) : IRequestHandler<AddAllVillageToDefaultCollectorCommand, Result<int>>
{
    public async Task<Result<int>> Handle(AddAllVillageToDefaultCollectorCommand request, CancellationToken cancellationToken)
    {
        List<Guid>? villages = await unitOfWork.Repository<Village>().Entities
            .Where(x => !x.IsDeleted)
            .Select(e => e.Id).ToListAsync(cancellationToken: cancellationToken);
        if(villages.Count != 0)
        {
            foreach(var village in villages)
            {
                CollectorVillage collectorVillage = new()
                {
                    CollectorId = Guid.Parse("64"),
                    VillageId = village,
                    CreatedBy = request.CreatedBy
                };
                var added = await unitOfWork.Repository<CollectorVillage>().AddAsync(collectorVillage);
            }
        }
        int count = await unitOfWork.Save(cancellationToken: cancellationToken);
        return await Result<int>.SuccessAsync(count);
    }
}


