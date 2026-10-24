using Zamzam.Domain.V2.Common;
using Zamzam.Domain.V2.Entites;

namespace Zamzam.Application.Features.V2.CollectorVillages.Commands.Delete;

public class CollectorVillageDeletedEvent(CollectorVillage collectorVillage) : BaseEvent
{
    public CollectorVillage CollectorVillage { get; } = collectorVillage;
}
