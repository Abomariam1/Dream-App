using Dream.Domain.V2.Common;
using Dream.Domain.V2.Entites;

namespace Dream.Application.Features.V2.Cities.Commands.DeleteCommand;

public class CityDeletedEvent(City city) : BaseEvent
{
    public City City => city;
}

