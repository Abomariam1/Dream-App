using Dream.Application.DTOs.V1;
using Dream.Application.Interfaces.Repositories;
using Dream.Domain.V1.Entites;
using Dream.Shared;
using MediatR;

namespace Dream.Application.Features.V1.Villages.Commands.UpdateArea;

public record VillageUpdateCommand : IRequest<Result<VillageDto>>
{
    public Guid VillageId { get; set; }
    public string ArabicName { get; set; } = "";
    public string EnglishName { get; set; } = "";
    public int PostalCode { get; set; }
    public int Population { get; set; }
    public decimal Area { get; set; }
    public string Location { get; set; } = "";
    public Guid CityId { get; set; }
    public Guid? UpdatedBy { get; set; }
    public DateTime? UpdatedDate { get; set; } = DateTime.Now;
}
internal class UpdateVillageCommandHandler(IUnitOfWork unitOfWork) : IRequestHandler<VillageUpdateCommand, Result<VillageDto>>
{
    public async Task<Result<VillageDto>> Handle(VillageUpdateCommand command, CancellationToken cancellationToken)
    {
        Village? exist = await unitOfWork.Repository<Village>().GetByIdAsync(command.VillageId);
        if(exist == null)
            return Result<VillageDto>.Failure("لم يتم العثور على القرية او المدينة !!!!");

        exist.Id = command.VillageId;
        exist.ArabicName = command.ArabicName;
        exist.EnglishName = command.EnglishName;
        exist.PostalCode = command.PostalCode;
        exist.Area = command.Area;
        exist.Population = command.Population;
        exist.Location = command.Location;
        exist.CityId = command.CityId;
        exist.UpdatedBy = command.UpdatedBy;
        exist.UpdatedDate = command.UpdatedDate;

        Village? updated = await unitOfWork.Repository<Village>().UpdateAsync(exist);
        updated.AddDomainEvent(new VillageUpdateEvent(updated));
        int count = await unitOfWork.Save(cancellationToken);
        return count > 0 ? await Result<VillageDto>.SuccessAsync((VillageDto)updated, $"تم تعديل المنطقة {exist.ArabicName}")
             : await Result<VillageDto>.FailureAsync("فشل في تعديل القرية او المدينة !!!");
    }
}
