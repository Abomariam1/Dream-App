using Dream.Domain.V1.Common;
using Dream.Domain.V1.Entites;

namespace Dream.Application.Features.V1.Cities.Commands.CreateCommand;
public class CityCreateEvent(City city): BaseEvent
{
    public City City => city;
}

