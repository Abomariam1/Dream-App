using Dream.Application.DTOs.V1;
using Dream.Application.Features.V1.CollectorVillages.Commands.CreateCommand;
using Dream.Application.Interfaces.Repositories;
using Dream.Domain.V1.Entites;
using Dream.Shared;
using MediatR;

namespace Dream.Application.Features.V1.Villages.Commands.CreateArea;

public record VillageCreateCommand : IRequest<Result<VillageDto>>
{
    public string ArabicName { get; set; } = "";
    public string EnglishName { get; set; } = "";
    public int PostalCode { get; set; }
    public string? Location { get; set; } = "";
    public Guid CityId { get; set; }
    public Guid? CreatedBy { get; set; }
}
internal class VillageCreateCommandHandler(IUnitOfWork unitOfWork) : IRequestHandler<VillageCreateCommand, Result<VillageDto>>
{
    public async Task<Result<VillageDto>> Handle(VillageCreateCommand request, CancellationToken cancellationToken)
    {
        var city = unitOfWork.Repository<City>().Entities.FirstOrDefault(x => x.Id == request.CityId);

        var collector = unitOfWork.Repository<Employee>().Entities.First(x => x.Name == "المحصل الافتراضي");
        var NewCollector = new Employee();
        Village? village = new()
        {
            Id = Guid.CreateVersion7(),
            ArabicName = request.ArabicName,
            EnglishName = request.EnglishName,
            PostalCode = request.PostalCode,
            Location = request.Location ?? "",
            City = city,
            CreatedBy = request.CreatedBy,
            CreatedDate = DateTime.Now,
        };
        Village addedVillage = await unitOfWork.Repository<Village>().AddAsync(village);


        CollectorVillage collectorVillage = new()
        {
            CollectorId = collector.Id,
            Village = addedVillage,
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
