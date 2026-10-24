using MediatR;
using Zamzam.Application.DTOs.V1;
using Zamzam.Application.Interfaces.Repositories;
using Zamzam.Domain.V1.Entites;
using Zamzam.Shared;

namespace Zamzam.Application.Features.V1.CollectorVillages.Commands.CreateCommand;

public record CollectorVillageCreateCommand : IRequest<Result<CollectorVillageDto>>
{
    public int CollectorId { get; set; }
    public int VillageId { get; set; }
    public string CreatedBy { get; set; } = string.Empty;

}

internal class CollectorVillageCreateCommandHandler(IUnitOfWork unitOfWork) : IRequestHandler<CollectorVillageCreateCommand, Result<CollectorVillageDto>>
{
    public async Task<Result<CollectorVillageDto>> Handle(CollectorVillageCreateCommand request, CancellationToken cancellationToken)
    {
        if(request.CollectorId == 0 || request.VillageId == 0)
            return await Result<CollectorVillageDto>.FailureAsync("يجب ادخال البيانات كاملة");
        var vilage = await unitOfWork.Repository<Village>().GetByIdAsync(request.VillageId);
        var collector = await unitOfWork.Repository<Employee>().GetByIdAsync(request.CollectorId);


        CollectorVillage collectorVillage = new();
        var IsExist = unitOfWork.Repository<CollectorVillage>().Entities
            .Where(x => x.VillageId == request.VillageId).FirstOrDefault();
        if(IsExist != null)
        {
            IsExist.CollectorId = request.CollectorId;
            IsExist.CollectorGuid = collector.EntityId;
            _ = await unitOfWork.Repository<CollectorVillage>().UpdateAsync(IsExist);
            int updated = await unitOfWork.Save(cancellationToken);
            return updated > 0 ? await Result<CollectorVillageDto>.SuccessAsync($"تم تسجيل  {vilage.ArabicName} للمحصل {collector.Name}") :
                await Result<CollectorVillageDto>.FailureAsync("لم يتم تسجيل المنطقة للمحصل");
        }

        var newvillage = new CollectorVillage
        {
            EntityId = Guid.CreateVersion7(),
            VillageId = request.VillageId,
            VillageGuid = vilage!.EntityId,
            CollectorId = request.CollectorId,
            CollectorGuid = collector!.EntityId,
        };


        var result = await unitOfWork.Repository<CollectorVillage>().AddAsync(newvillage);
        int count = await unitOfWork.Save(cancellationToken);

        return count > 0 ? await Result<CollectorVillageDto>.SuccessAsync(new CollectorVillageDto { CollectorId = request.CollectorId, VillageId = request.VillageId })
            : await Result<CollectorVillageDto>.FailureAsync("لم يتم تسجيل المنطقة للمحصل");
    }
}

