using MediatR;
using Zamzam.Application.Interfaces.Repositories;
using Zamzam.Domain.V1.Entites;
using Zamzam.Shared;

namespace Zamzam.Application.Features.V1.Seeding;

public record UpdateSalesTotalPrice : IRequest<Result<int>>;

internal class UpdateSalesTotalPriceHandler(IUnitOfWork unitOfWork) : IRequestHandler<UpdateSalesTotalPrice, Result<int>>
{
    public async Task<Result<int>> Handle(UpdateSalesTotalPrice request, CancellationToken cancellationToken)
    {
        var orders = unitOfWork.Repository<SaleOrder>().Entities
            .Where(x => !x.IsReturned);
        foreach(var order in orders)
        {
            var total = order.OrderDetails.Sum(x => x.TotalPrice);
            order.TotalPrice = total;
            var updeated = await unitOfWork.Repository<SaleOrder>().UpdateAsync(order);

        }
        var count = await unitOfWork.Save(cancellationToken);
        return count > 0 ? await Result<int>.SuccessAsync(count)
            : await Result<int>.FailureAsync(count);

    }
}

