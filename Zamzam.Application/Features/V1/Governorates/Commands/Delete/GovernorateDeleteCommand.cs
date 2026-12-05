using Dream.Application.DTOs.V1;
using Dream.Application.Interfaces.Repositories;
using Dream.Domain.V1.Entites;
using Dream.Shared;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Dream.Application.Features.V1.Governorates.Commands.Delete;

public record GovernorateDeleteCommand(Guid Id) : IRequest<Result<GovernorateDto>>;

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

