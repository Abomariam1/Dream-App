using Zamzam.Domain.V1.Common;
using Zamzam.Domain.V1.Common.Interfaces;

namespace Zamzam.Application.Features.V1.Sales.Commands.Create;

public class SaleCreatedEvent(IOrder saleOrder): BaseEvent
{

    public IOrder SaleOrder { get; set; } = saleOrder;
}
