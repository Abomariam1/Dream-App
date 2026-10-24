using MediatR;
using Zamzam.Application.DTOs.V1;
using Zamzam.Application.Features.V1.CollectorVillages.Commands.CreateCommand;
using Zamzam.Application.Interfaces.Repositories;
using Zamzam.Domain.V1.Entites;
using Zamzam.Shared;

namespace Zamzam.Application.Features.V1.Villages.Commands.CreateArea;

public record VillageCreateCommand : IRequest<Result<VillageDto>>
{
    public string ArabicName { get; set; } = "";
    public string EnglishName { get; set; } = "";
    public int PostalCode { get; set; }
    public string? Location { get; set; } = "";
    public int CityId { get; set; }
    public string? CreatedBy { get; set; }
    public DateTime? CreatedDate { get; set; } = DateTime.Now;
}
internal class VillageCreateCommandHandler(IUnitOfWork unitOfWork) : IRequestHandler<VillageCreateCommand, Result<VillageDto>>
{
    public async Task<Result<VillageDto>> Handle(VillageCreateCommand request, CancellationToken cancellationToken)
    {
        var city = unitOfWork.Repository<City>().Entities.FirstOrDefault(x => x.Id == request.CityId);
        var collector = unitOfWork.Repository<Employee>().Entities.FirstOrDefault(x => x.Id == 64);
        Village? village = new()
        {
            EntityId = Guid.CreateVersion7(),
            ArabicName = request.ArabicName,
            EnglishName = request.EnglishName,
            PostalCode = request.PostalCode,
            Location = request.Location ?? "",
            City = city,
            CityGuid = city?.EntityId ?? Guid.Empty,
            CreatedBy = request.CreatedBy,
            CreatedDate = DateTime.Now,
        };
        Village addedVillage = await unitOfWork.Repository<Village>().AddAsync(village);

        CollectorVillage collectorVillage = new()
        {
            CollectorId = 64,
            CollectorGuid = collector?.EntityId ?? Guid.Empty,
            Village = addedVillage,
            VillageGuid = addedVillage?.EntityId ?? Guid.Empty,
        };
        var addedCollectorVillage = await unitOfWork.Repository<CollectorVillage>().AddAsync(collectorVillage);
        addedVillage.AddDomainEvent(new VillageCreatedEvent(addedVillage));
        collectorVillage.AddDomainEvent(new CollectorVillageCreatedEvent(collectorVillage));
        addedCollectorVillage.AddDomainEvent(new CollectorVillageCreatedEvent(addedCollectorVillage));

        int count = await unitOfWork.Save(cancellationToken);
        VillageDto? conv = (VillageDto)addedVillage;
        return count > 0 ? await Result<VillageDto>.SuccessAsync(conv, $"تم اضافة {addedVillage?.ArabicName}")
            : await Result<VillageDto>.FailureAsync("فشل في تسجيل القرية او المدينة, برجاء المحاولة مرة اخرى ...");
    }
}
