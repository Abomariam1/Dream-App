using Zamzam.Domain.V1.Common;
using Zamzam.Domain.V1.Entites;

namespace Zamzam.Application.Features.V1.CollectorVillages.Commands.Delete;
public class CollectorVillageDeletedEvent(CollectorVillage collectorVillage): BaseEvent
{
    public CollectorVillage CollectorVillage { get; } = collectorVillage;
}
