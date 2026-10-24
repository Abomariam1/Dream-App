using Zamzam.Domain.V1.Common;
using Zamzam.Domain.V1.Entites;

namespace Zamzam.Application.Features.V1.InstallmentSaleOrders.Commands.Update;

public class InstallmetSaleOrderUpdatedEvent(InstallmentedSaleOrder installment): BaseEvent
{
    public InstallmentedSaleOrder Installment { get; set; } = installment;
}
