using Dream.Domain.V1.Common;
using Dream.Domain.V1.Entites;

namespace Dream.Application.Features.V1.Purchases.Commands.Create;

public class PurchaseCreatedEvent(PurchaseOrder purchaseOrder) : BaseEvent
{
    public PurchaseOrder PurchaseOrder => purchaseOrder;
}
