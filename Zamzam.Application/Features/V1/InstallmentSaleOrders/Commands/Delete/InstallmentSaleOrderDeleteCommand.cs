using Dream.Application.Features.V1.InstallmentSaleOrders.Commands.Create;
using Dream.Application.Interfaces.Repositories;
using Dream.Domain.V1.Entites;
using Dream.Shared;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Dream.Application.Features.V1.InstallmentSaleOrders.Commands.Delete;

public record InstallmentSaleOrderDeleteCommand(Guid Id) : IRequest<Result<int>>;

internal class InstallmentSaleOrderDeleteCommandHandler(IUnitOfWork unitOfWork) : IRequestHandler<InstallmentSaleOrderDeleteCommand, Result<int>>
{
    public async Task<Result<int>> Handle(InstallmentSaleOrderDeleteCommand request, CancellationToken cancellationToken)
    {
        InstallmentedSaleOrder? installOrder = await unitOfWork.Repository<InstallmentedSaleOrder>()
            .Entities.Include("OrderDetails").FirstOrDefaultAsync(x => x.Id == request.Id, cancellationToken: cancellationToken);
        if(installOrder == null)
            return await Result<int>.FailureAsync(0, "لم يتم العثور على الفاتورة");

        List<OrderDetail>? ordt = new();
        foreach(var order in installOrder.OrderDetails!)
        {
            OrderDetail detail = new()
            {
                OrderId = order.OrderId!,
                ProductId = order.ProductId,
                Quantity = order.Quantity,
                Price = order.Price,
                CreatedBy = order.CreatedBy,
            };
            ordt.Add(detail);
        }
        OrderDetalsCommand? orderDetails = new(ordt, unitOfWork);
        installOrder.OrderDetails = await orderDetails.DeleteSell();
        await unitOfWork.Repository<InstallmentedSaleOrder>().SoftDeleteAsync(installOrder.Id);
        installOrder.AddDomainEvent(new InstalmentOrderCreatedEvent(installOrder));
        await unitOfWork.Save(cancellationToken);

        return await Result<int>.SuccessAsync(1, "تم حذف الفاتورة");
    }
}
