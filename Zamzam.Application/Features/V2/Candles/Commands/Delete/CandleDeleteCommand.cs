using MediatR;
using Zamzam.Application.Interfaces.Repositories;
using Zamzam.Shared;

namespace Zamzam.Application.Features.V2.Candles.Commands.Delete;

public record CandleDeleteCommand(Guid CandleId) : IRequest<Result<int>>;

public class CandleDeleteCommandHandler(IZamzamDb context) : IRequestHandler<CandleDeleteCommand, Result<int>>
{
    public async Task<Result<int>> Handle(CandleDeleteCommand request, CancellationToken cancellationToken)
    {
        if(request.CandleId == Guid.Empty)
            return await Result<int>.FailureAsync("يجب ادخال رقم الشمعة للحذف");

        var del = context.Candles.FirstOrDefault(x => x.Id == request.CandleId);
        if(del != null)
            _ = context.Candles.Remove(del).Entity;
        del.AddDomainEvent(new CandleDeletedEvent(del));
        int count = await context.SaveChangesAsync(cancellationToken);
        return count > 0 ? await Result<int>.SuccessAsync(count, "تم حذف الشمعة بنجاح") :
            await Result<int>.FailureAsync("فشل في حذف الشمعة");
    }
}

