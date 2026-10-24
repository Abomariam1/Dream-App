using MediatR;
using Zamzam.Application.DTOs.V1;
using Zamzam.Application.Interfaces.Repositories;
using Zamzam.Domain.V1.Entites;
using Zamzam.Shared;

namespace Zamzam.Application.Features.V1.Cities.Commands.DeleteCommand;

public record CityDeleteCommand(int Id) : IRequest<Result<CityDto>>;

internal class CityDeleteCommandHandler(IUnitOfWork unitOfWork) : IRequestHandler<CityDeleteCommand, Result<CityDto>>
{
    public async Task<Result<CityDto>> Handle(CityDeleteCommand request, CancellationToken cancellationToken)
    {
        City? exist = await unitOfWork.Repository<City>().GetByIdAsync(request.Id);

        if(exist == null)
            return await Result<CityDto>.FailureAsync("لم يتم العثور على المركز");

        int vilages = unitOfWork.Repository<Village>().Entities
            .Count(x => x.CityId == request.Id);

        if(vilages > 0)
            return await Result<CityDto>.FailureAsync("لا يمكن حذف المركز لوجود قرى مسجله به, برجاء حذف القرى اولا");

        City? deleted = await unitOfWork.Repository<City>().SoftDeleteAsync(exist.Id);
        deleted?.AddDomainEvent(new CityDeleteEvent(deleted));
        int count = await unitOfWork.Save(cancellationToken);

        return count > 0 ? await Result<CityDto>.SuccessAsync("تم حذف المركز بنجاح")
            : await Result<CityDto>.FailureAsync("فشل في حذف المركز, برجاء المحاولة مرة اخرى !!!");
    }
}

