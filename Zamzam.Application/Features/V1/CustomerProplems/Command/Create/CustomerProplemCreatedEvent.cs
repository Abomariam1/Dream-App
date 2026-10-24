using Zamzam.Domain.V1.Common;
using Zamzam.Domain.V1.Entites;

namespace Zamzam.Application.Features.V1.CustomerProplems.Command.Create;
public class CustomerProplemCreatedEvent(CustomerProplem proplem): BaseEvent
{
    public CustomerProplem Proplem { get; } = proplem;
}

