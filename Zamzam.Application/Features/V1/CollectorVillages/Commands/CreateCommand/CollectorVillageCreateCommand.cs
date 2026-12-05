using Dream.Application.DTOs.V1;
using Dream.Application.Interfaces.Repositories;
using Dream.Domain.V1.Entites;
using Dream.Shared;
using MediatR;

namespace Dream.Application.Features.V1.CollectorVillages.Commands.CreateCommand;

public record CollectorVillageCreateCommand : IRequest<Result<CollectorVillageDto>>
{
    public Guid CollectorId { get; set; }
    public Guid VillageId { get; set; }
    public Guid CreatedBy { get; set; } = Guid.Empty;

}

internal class CollectorVillageCreateCommandHandler(IUnitOfWork unitOfWork) : IRequestHandler<CollectorVillageCreateCommand, Result<CollectorVillageDto>>
{
    public async Task<Result<CollectorVillageDto>> Handle(CollectorVillageCreateCommand request, CancellationToken cancellationToken)
    {
        if(request.CollectorId == Guid.Empty || request.VillageId == Guid.Empty)
            return await Result<CollectorVillageDto>.FailureAsync("يجب ادخال البيانات كاملة");
        var vilage = await unitOfWork.Repository<Village>().GetByIdAsync(request.VillageId);
        var collector = await unitOfWork.Repository<Employee>().GetByIdAsync(request.CollectorId);


        CollectorVillage collectorVillage = new();
        var IsExist = unitOfWork.Repository<CollectorVillage>().Entities
            .FirstOrDefault(x => x.VillageId == request.VillageId);
        if(IsExist != null)
        {
            var deleted = unitOfWork.Repository<CollectorVillage>().Context.Remove(IsExist).Entity;
            var count1 = await unitOfWork.Save(cancellationToken);
            CollectorVillage toUpdate = new()
            {
                CollectorId = request.CollectorId,
                VillageId = request.VillageId,
            };
            var update = await unitOfWork.Repository<CollectorVillage>().Context.AddAsync(toUpdate);
            int count0 = await unitOfWork.Save(cancellationToken);
            return count0 > 0 ? await Result<CollectorVillageDto>.SuccessAsync($"تم تسجيل  {vilage.ArabicName} للمحصل {collector.Name}") :
                await Result<CollectorVillageDto>.FailureAsync("لم يتم تسجيل المنطقة للمحصل");
        }

        var newvillage = new CollectorVillage
        {
            Id = Guid.CreateVersion7(),
            VillageId = request.VillageId,
            CollectorId = request.CollectorId,
        };


        var result = await unitOfWork.Repository<CollectorVillage>().AddAsync(newvillage);
        int count = await unitOfWork.Save(cancellationToken);

        return count > 0 ? await Result<CollectorVillageDto>.SuccessAsync(new CollectorVillageDto { CollectorId = request.CollectorId, VillageId = request.VillageId })
            : await Result<CollectorVillageDto>.FailureAsync("لم يتم تسجيل المنطقة للمحصل");
    }
}

