using Dream.Domain.V1.Common;
using Dream.Domain.V1.Entites;

namespace Dream.Application.Features.V1.Customers.Commands.Delete
{
    public class DeleteCustomerEvent(Customer customer): BaseEvent
    {
        public Customer Customer { get; set; } = customer;
    }
}
