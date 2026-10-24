using Zamzam.Domain.V1.Common;
using Zamzam.Domain.V1.Entites;

namespace Zamzam.Application.Features.V1.Cities.Commands.CreateCommand;
public class CityCreateEvent(City city): BaseEvent
{
    public City City => city;
}

