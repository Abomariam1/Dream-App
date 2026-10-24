using Zamzam.Domain.V1.Common;
using Zamzam.Domain.V1.Entites;

namespace Zamzam.Application.Features.V1.Sales.Commands.Delete
{
    public class SaleOrderDeletedEvent : BaseEvent
    {
        public SaleOrder SaleOrder { get; set; }
        public SaleOrderDeletedEvent(SaleOrder saleOrder)
        {
            SaleOrder = saleOrder;
        }
    }
}
