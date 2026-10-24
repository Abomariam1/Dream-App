using MediatR;
using Zamzam.Application.Interfaces.Repositories;
using Zamzam.Domain.V1.Entites;
using Zamzam.Shared;

namespace Zamzam.Application.Features.V1.Candles.Commands.Delete;

public record CandleDeleteCommand(int CandleId) : IRequest<Result<int>>;

public class CandleDeleteCommandHandler(IUnitOfWork unitOfWork) : IRequestHandler<CandleDeleteCommand, Result<int>>
{
    public async Task<Result<int>> Handle(CandleDeleteCommand request, CancellationToken cancellationToken)
    {
        if(request.CandleId <= 0)
            return await Result<int>.FailureAsync("يجب ادخال رقم الشمعة للحذف");

        var del = await unitOfWork.Repository<Candle>().SoftDeleteAsync(request.CandleId);
        del.AddDomainEvent(new CandleDeletedEvent(del));
        int count = await unitOfWork.Save(cancellationToken);

        return count > 0 ? await Result<int>.SuccessAsync(count, "تم حذف الشمعة بنجاح") :
            await Result<int>.FailureAsync("فشل في حذف الشمعة");
    }
}

