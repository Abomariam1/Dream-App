using MediatR;
using Zamzam.Application.Interfaces.Repositories;
using Zamzam.Domain.V1.Entites;
using Zamzam.Shared;

namespace Zamzam.Application.Features.V1.Villages.Commands.DeleteArea;

public record VillageDeleteCommand(int Id) : IRequest<Result<int>>;

internal class VillageDeleteCommandHandler(IUnitOfWork unitOfWork) : IRequestHandler<VillageDeleteCommand, Result<int>>
{
    public async Task<Result<int>> Handle(VillageDeleteCommand command, CancellationToken cancellationToken)
    {
        Village? exist = await unitOfWork.Repository<Village>().GetByIdAsync(command.Id);
        if(exist == null)
            return await Result<int>.FailureAsync($"لم يتم العثور على القرية او المدينة");
        Employee? defaultCollector = unitOfWork.Repository<Employee>().GetByName(x => x.Name == "محصل افتراضي");
        CollectorVillage? collectorVillage = unitOfWork.Repository<CollectorVillage>().Entities
            .FirstOrDefault(x => x.VillageId == exist.Id);
        if(collectorVillage != null)
        {
            collectorVillage.CollectorId = defaultCollector.Id;
            collectorVillage.CollectorGuid = defaultCollector.EntityId;
            CollectorVillage? updatedCollectorVillage = await unitOfWork.Repository<CollectorVillage>().UpdateAsync(collectorVillage);
        } else
        {
            collectorVillage = new CollectorVillage
            {
                CollectorId = defaultCollector.Id,
                CollectorGuid = defaultCollector.EntityId,
                VillageId = exist.Id,
                VillageGuid = exist.EntityId
            };
            CollectorVillage? addedCollectorVillage = await unitOfWork.Repository<CollectorVillage>().AddAsync(collectorVillage);
        }

        Village? deleted = await unitOfWork.Repository<Village>().SoftDeleteAsync(exist.Id);
        deleted.AddDomainEvent(new VillageDeletedEvent(deleted));

        int count = await unitOfWork.Save(cancellationToken);
        return count > 0 ? await Result<int>.SuccessAsync(exist.Id, $"تم حذف {deleted.ArabicName} بنجاح.")
           : await Result<int>.FailureAsync($"فشل في حذف القرية او المدينة"); ;

    }
}
