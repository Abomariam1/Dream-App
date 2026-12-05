using Dream.Domain.V1.Common;
using Dream.Domain.V1.Entites;

namespace Dream.Application.Features.V1.ReturnPurchases.Commands.Create;

public class ReturnPurchasesCreatedEvent(ReturnPurchaseOrder returnPurchase) : BaseEvent
{
    public ReturnPurchaseOrder ReturnPurchase => returnPurchase;

}
