using Zamzam.Domain.V1.Common;
using Zamzam.Domain.V1.Entites;

namespace Zamzam.Application.Features.V1.Customers.Commands.Update;

public class UpdateCustomerEvent(Customer customer): BaseEvent
{
    public Customer Customer { get; set; } = customer;
}
