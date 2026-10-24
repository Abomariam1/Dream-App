using MediatR;
using Microsoft.EntityFrameworkCore;
using Zamzam.Application.DTOs.V1;
using Zamzam.Application.Interfaces.Repositories;
using Zamzam.Domain.V1.Entites;
using Zamzam.Shared;

namespace Zamzam.Application.Features.V1.Governorates.Commands.Delete;

public record GovernorateDeleteCommand(int Id) : IRequest<Result<GovernorateDto>>;

internal class GovernorateDeleteCommandHandler(IUnitOfWork unitOfWork) : IRequestHandler<GovernorateDeleteCommand, Result<GovernorateDto>>
{
    public async Task<Result<GovernorateDto>> Handle(GovernorateDeleteCommand request, CancellationToken cancellationToken)
    {
        Governorate? exist = await unitOfWork.Repository<Governorate>().GetByIdAsync(request.Id);

        if(exist == null)
            return await Result<GovernorateDto>.FailureAsync("لم يتم العثور على المحافظة");

        var vilages = await unitOfWork.Repository<City>().Entities
            .CountAsync(x => x.GovernorateId == request.Id, cancellationToken);

        if(vilages > 0)
            return await Result<GovernorateDto>.FailureAsync("لا يمكن حذف المحافظة لوجود مراكز مسجله به, برجاء حذف المراكز اولا");

        Governorate? deleted = await unitOfWork.Repository<Governorate>().SoftDeleteAsync(exist.Id);
        deleted?.AddDomainEvent(new GovernorateDeletedEvent(deleted));
        int count = await unitOfWork.Save(cancellationToken);

        return count > 0 ? await Result<GovernorateDto>.SuccessAsync("تم حذف المحافظة بنجاح")
            : await Result<GovernorateDto>.FailureAsync("فشل في حذف المحافظة, برجاء المحاولة مرة اخرى !!!");

    }
}

