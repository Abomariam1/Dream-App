using MediatR;
using Zamzam.Application.Interfaces.Repositories;
using Zamzam.Domain.V1.Entites;

namespace Zamzam.Application.Features.V1.Sales.Commands.Create.EventHandler;

public class OrderDetailsCreatedEventHandler(IUnitOfWork unitOfWork) : INotificationHandler<OrderDetailsCreatedEvent>
{
    public async Task Handle(OrderDetailsCreatedEvent notification, CancellationToken cancellationToken)
    {
        if(notification.OrderDetails is not null && notification.OrderDetails is ICollection<OrderDetail> orderdetails)
        {
            foreach(var orderDetail in notification.OrderDetails)
            {
                Item? product = unitOfWork.Repository<Item>().Entities
                    .FirstOrDefault(x => x.Id == orderDetail.ItemId);

                if(product == null)
                    return;

                product.Balance -= orderDetail.Quantity;
                product.UpdatedDate = DateTime.UtcNow;
                product.UpdatedBy = orderDetail.CreatedBy;
                unitOfWork.Repository<Item>().Update(product);
            }
        }
        await Task.CompletedTask;
    }
}
