using Zamzam.Domain.V1.Common;
using Zamzam.Domain.V1.Entites;

namespace Zamzam.Application.Features.V1.InstallmentSaleOrders.Commands.Delete;

public class InstallmentSaleOrderDeletedEvent(InstallmentedSaleOrder installmentedSaleOrder): BaseEvent
{
    public InstallmentedSaleOrder InstallmentedSaleOrder { get; } = installmentedSaleOrder;
}
