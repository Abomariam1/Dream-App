using Dream.Domain.V1.Common;
using Dream.Domain.V1.Entites;

namespace Dream.Application.Features.V1.Maintainences.Commands.Delete;
public class MaintenanceDeletedEvent(Maintenance maintenance): BaseEvent
{
    public Maintenance Maintenance { get; } = maintenance;
}

