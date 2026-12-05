using Dream.Application.DTOs.V1;
using Dream.Application.Interfaces.Repositories;
using Dream.Domain.V1.Entites;
using Dream.Shared;
using MediatR;

namespace Dream.Application.Features.V1.Cities.Commands.CreateCommand;

public record CityCreateCommand : IRequest<Result<CityDto>>
{
    public string ArabicName { get; set; } = "";
    public string EnglishName { get; set; } = "";
    public string Capital { get; set; } = "";
    public int Population { get; set; }
    public decimal Area { get; set; }
    public string Location { get; set; } = "";
    public Guid GovernorateId { get; set; }
    public Guid CreatedBy { get; set; } = Guid.Empty;
}

internal class CityCreateCommandHandler(IUnitOfWork unitOfWork) : IRequestHandler<CityCreateCommand, Result<CityDto>>
{
    public async Task<Result<CityDto>> Handle(CityCreateCommand request, CancellationToken cancellationToken)
    {
        var exist = await unitOfWork.Repository<City>()
            .GetByNameAsync(x => x.ArabicName == request.ArabicName && x.GovernorateId == request.GovernorateId);
        if(exist != null && exist.Id != Guid.Empty)
            return await Result<CityDto>.FailureAsync("هذا المركز مسجل من قبل");

        var gov = await unitOfWork.Repository<Governorate>().GetByIdAsync(request.GovernorateId);
        if(gov is null)
            return await Result<CityDto>.FailureAsync("لم يتم العثور على المحافظة");

        City city = new()
        {
            Id = Guid.CreateVersion7(),
            ArabicName = request.ArabicName,
            EnglishName = request.EnglishName,
            Capital = request.Capital,
            Population = request.Population,
            Area = request.Area,
            Location = request.Location,
            Governorate = gov,
            CreatedBy = request.CreatedBy,
            CreatedDate = DateTime.Now,
        };
        City? added = await unitOfWork.Repository<City>().AddAsync(city);
        added?.AddDomainEvent(new CityCreateEvent(added));
        int count = await unitOfWork.Save(cancellationToken);
        return count > 0 ? await Result<CityDto>.SuccessAsync((CityDto)added, "تم تسجيل المركز بنجاح") :
                         await Result<CityDto>.FailureAsync("فشل في تسجيل المركز برجاء,المحاولة مرة اخرى !!!!");

    }
}
