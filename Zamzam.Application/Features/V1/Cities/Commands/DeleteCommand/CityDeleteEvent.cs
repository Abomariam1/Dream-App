using Zamzam.Domain.V1.Common;
using Zamzam.Domain.V1.Entites;

namespace Zamzam.Application.Features.V1.Cities.Commands.DeleteCommand;
public class CityDeleteEvent(City city): BaseEvent
{
    public City City => city;
}

