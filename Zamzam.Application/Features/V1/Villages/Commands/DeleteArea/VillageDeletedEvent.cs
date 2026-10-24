using Zamzam.Domain.V1.Common;
using Zamzam.Domain.V1.Entites;

namespace Zamzam.Application.Features.V1.Villages.Commands.DeleteArea;

public class VillageDeletedEvent(Village village): BaseEvent
{
    public Village Village { get; } = village;
}
