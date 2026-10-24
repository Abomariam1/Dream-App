using Zamzam.Domain.V1.Common;
using Zamzam.Domain.V1.Entites;

namespace Zamzam.Application.Features.V1.Purchases.Commands.Update;

public class PurchaseUpdatedEvent(PurchaseOrder purchaseOrder): BaseEvent
{
    public PurchaseOrder PurchaseOrder { get; } = purchaseOrder;
}
