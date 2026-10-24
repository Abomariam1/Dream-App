using MediatR;
using Zamzam.Application.DTOs.V1;
using Zamzam.Application.Interfaces.Repositories;
using Zamzam.Domain.V1.Entites;
using Zamzam.Shared;

namespace Zamzam.Application.Features.V1.Cities.Commands.UpdateCommand;

public record CityUpdateCommand : IRequest<Result<CityDto>>
{
    public int CityId { get; set; }
    public string ArabicName { get; set; } = "";
    public string EnglishName { get; set; } = "";
    public string Capital { get; set; } = "";
    public int Population { get; set; }
    public decimal Area { get; set; }
    public string Location { get; set; } = "";
    public int GovernorateId { get; set; }
    public string? UpdatedBy { get; set; } = string.Empty;

}

internal class CityUpdateCommandHandler(IUnitOfWork unitOfWork) : IRequestHandler<CityUpdateCommand, Result<CityDto>>
{
    public async Task<Result<CityDto>> Handle(CityUpdateCommand request, CancellationToken cancellationToken)
    {
        var exist = await unitOfWork.Repository<City>().GetByIdAsync(request.CityId);
        if(exist == null)
            return await Result<CityDto>.FailureAsync("لم يتم العثور على المركز");

        exist.Id = request.CityId;
        exist.ArabicName = request.ArabicName;
        exist.EnglishName = request.EnglishName;
        exist.Capital = request.Capital;
        exist.Population = request.Population;
        exist.Area = request.Area;
        exist.Location = request.Location;
        exist.GovernorateId = request.GovernorateId;
        exist.UpdatedBy = request.UpdatedBy;
        exist.UpdatedDate = DateTime.Now;

        City? updated = await unitOfWork.Repository<City>().UpdateAsync(exist);
        updated?.AddDomainEvent(new CityUpdateEvent(updated));
        int count = await unitOfWork.Save(cancellationToken);
        return count > 0 ? await Result<CityDto>.SuccessAsync((CityDto)updated, "تم تعديل المركز بنجاح") :
                         await Result<CityDto>.FailureAsync("فشل في تعديل المركز, برجاء المحاولة مرة اخرى !!!!");

    }
}
