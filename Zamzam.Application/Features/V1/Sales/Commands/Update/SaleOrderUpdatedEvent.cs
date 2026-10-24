using Zamzam.Domain.V1.Common;
using Zamzam.Domain.V1.Entites;

namespace Zamzam.Application.Features.V1.Sales.Commands.Update
{
    public class SaleOrderUpdatedEvent : BaseEvent
    {
        public SaleOrder SaleOrder { get; set; }
        public SaleOrderUpdatedEvent(SaleOrder saleOrder)
        {
            SaleOrder = saleOrder;
        }
    }
}
