using Dream.Domain.V1.Common;
using Dream.Domain.V1.Entites;

namespace Dream.Application.Features.V1.InstallmentSaleOrders.Commands.Delete;

public class InstallmentSaleOrderDeletedEvent(InstallmentedSaleOrder installmentedSaleOrder) : BaseEvent
{
    public InstallmentedSaleOrder InstallmentedSaleOrder => installmentedSaleOrder;
}
