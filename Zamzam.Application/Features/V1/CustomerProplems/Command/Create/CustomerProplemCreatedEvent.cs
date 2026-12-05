using Dream.Domain.V1.Common;
using Dream.Domain.V1.Entites;

namespace Dream.Application.Features.V1.CustomerProplems.Command.Create;
public class CustomerProplemCreatedEvent(CustomerProplem proplem): BaseEvent
{
    public CustomerProplem Proplem { get; } = proplem;
}

