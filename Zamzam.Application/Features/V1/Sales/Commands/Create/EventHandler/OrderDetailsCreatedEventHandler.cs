using MediatR;
using Dream.Application.Interfaces.Repositories;
using Dream.Domain.V1.Entites;

namespace Dream.Application.Features.V1.Sales.Commands.Create.EventHandler;

public class OrderDetailsCreatedEventHandler(IUnitOfWork unitOfWork) : INotificationHandler<OrderDetailsCreatedEvent>
{
    public async Task Handle(OrderDetailsCreatedEvent notification, CancellationToken cancellationToken)
    {
        if(notification.OrderDetails is not null && notification.OrderDetails is ICollection<OrderDetail> orderdetails)
        {
            foreach(var orderDetail in notification.OrderDetails)
            {
                Product? product = unitOfWork.Repository<Product>().Entities
                    .FirstOrDefault(x => x.Id == orderDetail.ProductId);

                if(product == null)
                    return;

                product.Balance -= orderDetail.Quantity;
                product.UpdatedDate = DateTime.UtcNow;
                product.UpdatedBy = orderDetail.CreatedBy;
                unitOfWork.Repository<Product>().Update(product);
            }
        }
        await Task.CompletedTask;
    }
}
