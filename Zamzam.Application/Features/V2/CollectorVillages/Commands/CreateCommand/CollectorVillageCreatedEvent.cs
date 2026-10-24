using Zamzam.Domain.V2.Common;
using Zamzam.Domain.V2.Entites;

namespace Zamzam.Application.Features.V2.CollectorVillages.Commands.CreateCommand;

public class CollectorVillageCreatedEvent(CollectorVillage collectorVillage) : BaseEvent
{
    public CollectorVillage CollectorVillage { get; } = collectorVillage;
}

