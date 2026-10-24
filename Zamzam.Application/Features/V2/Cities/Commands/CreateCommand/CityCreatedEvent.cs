using Zamzam.Domain.V2.Common;
using Zamzam.Domain.V2.Entites;

namespace Zamzam.Application.Features.V2.Cities.Commands.CreateCommand;

public class CityCreatedEvent(City city) : BaseEvent
{
    public City City => city;
}

