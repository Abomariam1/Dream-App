using Zamzam.Domain.V2.Common;
using Zamzam.Domain.V2.Entites;

namespace Zamzam.Application.Features.V2.Cities.Commands.UpdateCommand;

public class CityUpdatedEvent(City city) : BaseEvent
{
    public City City => city;
}

