using Dream.Application.DTOs.V1;
using Dream.Application.Interfaces.Repositories;
using Dream.Domain.V1.Entites;
using Dream.Shared;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Dream.Application.Features.V1.CollectorVillages.Commands.Delete;

public record CollectorVillageDeleteCommand() : IRequest<Result<CollectorVillageDto>>
{
    public Guid CollectorId { get; set; }
    public Guid VillageId { get; set; }
}

internal class CollectorVillageDeleteCommandHandler(IUnitOfWork unitOfWork) : IRequestHandler<CollectorVillageDeleteCommand, Result<CollectorVillageDto>>
{
    public async Task<Result<CollectorVillageDto>> Handle(CollectorVillageDeleteCommand request, CancellationToken cancellationToken)
    {

        CollectorVillage village = new();

        var villages = unitOfWork.Repository<CollectorVillage>().Entities
            .Where(x => x.VillageId == request.VillageId)
            .Include(x => x.Employee)
            .ToList();
        if(villages.Count != 0)
        {
            if(villages.Count != 1)
                foreach(var vilag in villages)
                {
                    if(vilag.Employee.Name == "المحصل الافتراضي")
                        continue;

                    unitOfWork.Repository<CollectorVillage>().HardDelete(vilag);
                }

            village = villages.First();

            if(village.CollectorId != request.CollectorId && village.Employee.Name != "المحصل الافتراضي")
                return await Result<CollectorVillageDto>.FailureAsync($"هذه المنطقة مسجلة لدى المحصل  {village.Employee?.Name ?? ""}");
        }
        var defaultcollector = unitOfWork.Repository<Employee>().Entities
            .First(x => x.Name == "المحصل الافتراضي");
        village.Employee = defaultcollector;
        var toUpdated = village != null ? await unitOfWork.Repository<CollectorVillage>()
            .UpdateAsync(village) : null;

        village?.AddDomainEvent(new CollectorVillageDeletedEvent(village));

        int count = await unitOfWork.Save(cancellationToken);

        return count > 0 ? await Result<CollectorVillageDto>.SuccessAsync((CollectorVillageDto)toUpdated)
            : await Result<CollectorVillageDto>.FailureAsync("لم يتم حذف تسجيل المنطقة للمحصل");

    }
}
