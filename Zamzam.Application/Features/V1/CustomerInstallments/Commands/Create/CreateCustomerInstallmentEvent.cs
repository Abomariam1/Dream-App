using Dream.Domain.V1.Common;
using Dream.Domain.V1.Entites;

namespace Dream.Application.Features.V1.CustomerInstallments.Commands.Create;
public class CreateCustomerInstallmentEvent(CustomerInstallment customerInstallment): BaseEvent
{
    public CustomerInstallment CustomerInstallment { get; } = customerInstallment;
}

