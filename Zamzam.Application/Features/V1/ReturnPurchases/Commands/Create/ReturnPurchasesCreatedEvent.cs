using Zamzam.Domain.V1.Common;
using Zamzam.Domain.V1.Entites;

namespace Zamzam.Application.Features.V1.ReturnPurchases.Commands.Create;
public class ReturnPurchasesCreatedEvent(ReturnPurchaseOrder returnPurchase): BaseEvent
{
    public ReturnPurchaseOrder ReturnPurchase { get; } = returnPurchase;

}
