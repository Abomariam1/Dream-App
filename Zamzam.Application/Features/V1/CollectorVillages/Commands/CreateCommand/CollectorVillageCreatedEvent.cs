using Dream.Domain.V1.Common;
using Dream.Domain.V1.Entites;

namespace Dream.Application.Features.V1.CollectorVillages.Commands.CreateCommand;
public class CollectorVillageCreatedEvent(CollectorVillage collectorVillage): BaseEvent
{
    public CollectorVillage CollectorVillage { get; } = collectorVillage;
}

