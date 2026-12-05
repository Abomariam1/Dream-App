using Dream.Domain.V1.Common;
using Dream.Domain.V1.Entites;

namespace Dream.Application.Features.V1.Sales.Commands.Delete;

public class SaleOrderDeletedEvent(SaleOrder saleOrder) : BaseEvent
{
    public SaleOrder SaleOrder => saleOrder;
}
