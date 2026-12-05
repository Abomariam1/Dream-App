using Dream.Domain.V2.Common;
using Dream.Domain.V2.Entites;

namespace Dream.Application.Features.V2.Cities.Commands.UpdateCommand;

public class CityUpdatedEvent(City city) : BaseEvent
{
    public City City => city;
}

