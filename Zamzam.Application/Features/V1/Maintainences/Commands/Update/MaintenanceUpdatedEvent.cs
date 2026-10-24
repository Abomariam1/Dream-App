using Zamzam.Domain.V1.Common;
using Zamzam.Domain.V1.Entites;

namespace Zamzam.Application.Features.V1.Maintainences.Commands.Update;
public class MaintenanceUpdatedEvent(Maintenance maintenance): BaseEvent
{
    public Maintenance Maintenance { get; } = maintenance;
}

