using Zamzam.Domain.V1.Common;
using Zamzam.Domain.V1.Entites;

namespace Zamzam.Application.Features.V1.CollectorVillages.Commands.CreateCommand;
public class CollectorVillageCreatedEvent(CollectorVillage collectorVillage): BaseEvent
{
    public CollectorVillage CollectorVillage { get; } = collectorVillage;
}

