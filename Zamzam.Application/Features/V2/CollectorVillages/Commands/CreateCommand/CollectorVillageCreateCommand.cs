using MediatR;
using Zamzam.Application.DTOs.V2;
using Zamzam.Application.Interfaces.Repositories;
using Zamzam.Domain.V2.Entites;
using Zamzam.Shared;

namespace Zamzam.Application.Features.V2.CollectorVillages.Commands.CreateCommand;

public record CollectorVillageCreateCommand : IRequest<Result<CollectorVillageDto>>
{
    public Guid CollectorId { get; set; }
    public Guid VillageId { get; set; }
    public Guid CreatedBy { get; set; } = Guid.Empty;

}

internal class CollectorVillageCreateCommandHandler(IZamzamDb dbContext) : IRequestHandler<CollectorVillageCreateCommand, Result<CollectorVillageDto>>
{
    public async Task<Result<CollectorVillageDto>> Handle(CollectorVillageCreateCommand request, CancellationToken cancellationToken)
    {
        var IsExist = dbContext.CollectorVillages.FirstOrDefault(x => x.CollectorId == request.CollectorId && x.VillageId == request.VillageId);

        if(IsExist != null)
            return await Result<CollectorVillageDto>.FailureAsync("هذه المنطقة مسجلة لهذا المحصل من قبل");

        var newvillage = new CollectorVillage
        {

            VillageId = request.VillageId,
            CollectorId = request.CollectorId,
            CreatedBy = request.CreatedBy,
        };
        newvillage.AddDomainEvent(new CollectorVillageCreatedEvent(newvillage));

        var result = await dbContext.CollectorVillages.AddAsync(newvillage, cancellationToken);

        int count = await dbContext.SaveChangesAsync(cancellationToken);

        return count > 0 ? await Result<CollectorVillageDto>.SuccessAsync(new CollectorVillageDto { CollectorId = request.CollectorId, VillageId = request.VillageId })
            : await Result<CollectorVillageDto>.FailureAsync("لم يتم تسجيل المنطقة للمحصل");
    }
}

