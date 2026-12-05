using Dream.Domain.V2.Common;
using Dream.Domain.V2.Entites;

namespace Dream.Application.Features.V2.CollectorVillages.Commands.CreateCommand;

public class CollectorVillageCreatedEvent(CollectorVillage collectorVillage) : BaseEvent
{
    public CollectorVillage CollectorVillage { get; } = collectorVillage;
}

