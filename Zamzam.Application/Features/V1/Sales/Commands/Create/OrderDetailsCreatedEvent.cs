using Zamzam.Domain.V1.Common;
using Zamzam.Domain.V1.Entites;

namespace Zamzam.Application.Features.V1.Sales.Commands.Create;
public class OrderDetailsCreatedEvent(ICollection<OrderDetail> orderDetails): BaseEvent
{
    public ICollection<OrderDetail> OrderDetails { get; } = orderDetails;
}
