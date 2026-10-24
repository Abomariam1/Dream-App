using Zamzam.Domain.V1.Common;
using Zamzam.Domain.V1.Entites;

namespace Zamzam.Application.Features.V1.InstallmentSaleOrders.Commands.Create;

public class InstalmentOrderCreatedEvent(InstallmentedSaleOrder installmented): BaseEvent
{
    public InstallmentedSaleOrder installmented { get; } = installmented;
}
