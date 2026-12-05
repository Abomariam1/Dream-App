using Dream.Application.Interfaces.Repositories;
using Dream.Domain.V1.Entites;
using Dream.Shared;
using MediatR;

namespace Dream.Application.Features.V1.Villages.Commands.DeleteArea;

public record VillageDeleteCommand(Guid Id) : IRequest<Result<Guid>>;

internal class VillageDeleteCommandHandler(IUnitOfWork unitOfWork) : IRequestHandler<VillageDeleteCommand, Result<Guid>>
{
    public async Task<Result<Guid>> Handle(VillageDeleteCommand command, CancellationToken cancellationToken)
    {
        Village? exist = await unitOfWork.Repository<Village>().GetByIdAsync(command.Id);
        if(exist == null)
            return await Result<Guid>.FailureAsync($"لم يتم العثور على القرية او المدينة");
        Employee? defaultCollector = unitOfWork.Repository<Employee>().GetByName(x => x.Name == "المحصل الافتراضي");
        CollectorVillage? collectorVillage = unitOfWork.Repository<CollectorVillage>().Entities
            .FirstOrDefault(x => x.VillageId == exist.Id);
        if(collectorVillage != null)
        {
            collectorVillage.CollectorId = defaultCollector.Id;
            CollectorVillage? updatedCollectorVillage = await unitOfWork.Repository<CollectorVillage>().UpdateAsync(collectorVillage);
        } else
        {
            collectorVillage = new CollectorVillage
            {
                CollectorId = defaultCollector.Id,
                VillageId = exist.Id,
            };
            CollectorVillage? addedCollectorVillage = await unitOfWork.Repository<CollectorVillage>().AddAsync(collectorVillage);
        }

        Village? deleted = await unitOfWork.Repository<Village>().SoftDeleteAsync(exist.Id);
        deleted.AddDomainEvent(new VillageDeletedEvent(deleted));

        int count = await unitOfWork.Save(cancellationToken);
        return count > 0 ? await Result<Guid>.SuccessAsync(exist.Id, $"تم حذف {deleted.ArabicName} بنجاح.")
           : await Result<Guid>.FailureAsync($"فشل في حذف القرية او المدينة"); ;

    }
}
