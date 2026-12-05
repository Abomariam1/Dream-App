using Dream.Domain.V1.Common;
using Dream.Domain.V1.Entites;

namespace Dream.Application.Features.V1.InstallmentSaleOrders.Commands.Create;

public class InstalmentOrderCreatedEvent(InstallmentedSaleOrder installmented) : BaseEvent
{
    public InstallmentedSaleOrder Installmented => installmented;
}
