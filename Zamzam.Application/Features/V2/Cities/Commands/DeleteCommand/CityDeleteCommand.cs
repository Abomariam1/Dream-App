using MediatR;
using Microsoft.EntityFrameworkCore;
using Zamzam.Application.Interfaces.Repositories;
using Zamzam.Shared;

namespace Zamzam.Application.Features.V2.Cities.Commands.DeleteCommand;

public record CityDeleteCommand(Guid Id) : IRequest<Result<int>>;

internal class CityDeleteCommandHandler(IZamzamDb dbContext) : IRequestHandler<CityDeleteCommand, Result<int>>
{
    public async Task<Result<int>> Handle(CityDeleteCommand request, CancellationToken cancellationToken)
    {
        var exist = await dbContext.Cities.FirstOrDefaultAsync(x => x.Id == request.Id, cancellationToken);

        if(exist == null)
            return await Result<int>.FailureAsync(0, "لم يتم العثور على المركز");

        int vilages = dbContext.Villages.Where(x => x.CityId == exist.Id)
            .Count(x => x.CityId == request.Id);

        if(vilages > 0)
            return await Result<int>.FailureAsync(0, "لا يمكن حذف المركز لوجود قرى مسجله به, برجاء حذف القرى اولا");
        exist.IsDeleted = true;
        var deleted = dbContext.Cities.Update(exist).Entity;
        deleted?.AddDomainEvent(new CityDeletedEvent(deleted));
        int count = await dbContext.SaveChangesAsync(cancellationToken);

        return count > 0 ? await Result<int>.SuccessAsync($"{count}")
            : await Result<int>.FailureAsync("فشل في حذف المركز, برجاء المحاولة مرة اخرى !!!");
    }
}

