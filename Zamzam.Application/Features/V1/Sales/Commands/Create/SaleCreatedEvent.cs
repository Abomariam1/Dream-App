using Dream.Domain.V1.Common;
using Dream.Domain.V1.Common.Interfaces;

namespace Dream.Application.Features.V1.Sales.Commands.Create;

public class SaleCreatedEvent(IOrder saleOrder): BaseEvent
{

    public IOrder SaleOrder { get; set; } = saleOrder;
}
