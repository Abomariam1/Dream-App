using Zamzam.Domain.V1.Common;
using Zamzam.Domain.V1.Entites;

namespace Zamzam.Application.Features.V1.CustomerInstallments.Commands.Create;
public class CreateCustomerInstallmentEvent(CustomerInstallment customerInstallment): BaseEvent
{
    public CustomerInstallment CustomerInstallment { get; } = customerInstallment;
}

