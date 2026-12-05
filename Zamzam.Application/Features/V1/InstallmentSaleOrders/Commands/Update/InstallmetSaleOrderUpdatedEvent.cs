using Dream.Domain.V1.Common;
using Dream.Domain.V1.Entites;

namespace Dream.Application.Features.V1.InstallmentSaleOrders.Commands.Update;

public class InstallmetSaleOrderUpdatedEvent(InstallmentedSaleOrder installment) : BaseEvent
{
    public InstallmentedSaleOrder Installment => installment;
}
