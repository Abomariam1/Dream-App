using Dream.Application.DTOs.V1;
using Dream.Application.Interfaces.Repositories;
using Dream.Domain.V1.Entites;
using Dream.Shared;
using MediatR;

namespace Dream.Application.Features.V1.Cities.Commands.DeleteCommand;

public record CityDeleteCommand(Guid Id) : IRequest<Result<CityDto>>;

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

