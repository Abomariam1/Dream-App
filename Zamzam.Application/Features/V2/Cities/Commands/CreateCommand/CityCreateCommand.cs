using MediatR;
using Zamzam.Application.DTOs.V2.CityDTOs;
using Zamzam.Application.Interfaces.Repositories;
using Zamzam.Domain.V2.Entites;
using Zamzam.Shared;

namespace Zamzam.Application.Features.V2.Cities.Commands.CreateCommand;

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

internal class CityCreateCommandHandler(IZamzamDb context) : IRequestHandler<CityCreateCommand, Result<CityDto>>
{
    public async Task<Result<CityDto>> Handle(CityCreateCommand request, CancellationToken cancellationToken)
    {
        var exist = context.Cities.FirstOrDefault(x => x.ArabicName == request.ArabicName && x.GovernorateId == request.GovernorateId);
        if(exist != null && exist.Id != Guid.Empty)
            return await Result<CityDto>.FailureAsync("هذا المركز مسجل من قبل");

        var gov = context.Governorates.FirstOrDefault(x => x.Id == request.GovernorateId);
        if(gov is null || gov.Id == Guid.Empty)
            return await Result<CityDto>.FailureAsync("لم يتم العثور على المحافظة");

        City city = new()
        {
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
        var added = await context.Cities.AddAsync(city);
        city.AddDomainEvent(new CityCreatedEvent(city));
        int count = await context.SaveChangesAsync(cancellationToken);

        return count > 0 ? await Result<CityDto>.SuccessAsync((CityDto)city, "تم تسجيل المركز بنجاح") :
                         await Result<CityDto>.FailureAsync("فشل في تسجيل المركز برجاء,المحاولة مرة اخرى !!!!");

    }
}
