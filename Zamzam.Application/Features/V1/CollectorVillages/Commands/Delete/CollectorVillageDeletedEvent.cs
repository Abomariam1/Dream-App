using Dream.Domain.V1.Common;
using Dream.Domain.V1.Entites;

namespace Dream.Application.Features.V1.CollectorVillages.Commands.Delete;
public class CollectorVillageDeletedEvent(CollectorVillage collectorVillage): BaseEvent
{
    public CollectorVillage CollectorVillage { get; } = collectorVillage;
}
