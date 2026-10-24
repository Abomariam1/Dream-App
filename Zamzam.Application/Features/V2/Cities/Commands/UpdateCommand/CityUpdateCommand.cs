using MediatR;
using Microsoft.EntityFrameworkCore;
using Zamzam.Application.DTOs.V2.CityDTOs;
using Zamzam.Application.Interfaces.Repositories;
using Zamzam.Shared;

namespace Zamzam.Application.Features.V2.Cities.Commands.UpdateCommand;

public record CityUpdateCommand : IRequest<Result<CityDto>>
{
    public Guid CityId { get; set; }
    public string ArabicName { get; set; } = "";
    public string EnglishName { get; set; } = "";
    public string Capital { get; set; } = "";
    public int Population { get; set; }
    public decimal Area { get; set; }
    public string Location { get; set; } = "";
    public Guid GovernorateId { get; set; }
    public Guid? UpdatedBy { get; set; } = Guid.Empty;

}

internal class CityUpdateCommandHandler(IZamzamDb dbContext) : IRequestHandler<CityUpdateCommand, Result<CityDto>>
{
    public async Task<Result<CityDto>> Handle(CityUpdateCommand request, CancellationToken cancellationToken)
    {
        var exist = await dbContext.Cities.FirstOrDefaultAsync(x => x.Id == request.CityId);
        if(exist == null)
            return await Result<CityDto>.FailureAsync("لم يتم العثور على المركز");

        exist.ArabicName = request.ArabicName;
        exist.EnglishName = request.EnglishName;
        exist.Capital = request.Capital;
        exist.Population = request.Population;
        exist.Area = request.Area;
        exist.Location = request.Location;
        exist.GovernorateId = request.GovernorateId;
        exist.UpdatedBy = request.UpdatedBy;
        exist.UpdatedDate = DateTime.Now;

        _ = dbContext.Cities.Update(exist).Entity;
        exist?.AddDomainEvent(new CityUpdatedEvent(exist));
        int count = await dbContext.SaveChangesAsync(cancellationToken);
        return count > 0 ? await Result<CityDto>.SuccessAsync((CityDto)exist, "تم تعديل المركز بنجاح") :
                         await Result<CityDto>.FailureAsync("فشل في تعديل المركز, برجاء المحاولة مرة اخرى !!!!");

    }
}
