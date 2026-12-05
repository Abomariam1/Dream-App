using Dream.Domain.V1.Common;
using Dream.Domain.V1.Entites;

namespace Dream.Application.Features.V1.MaintenanceDetails.Commands.Create;
public class MaintenanceDetailsCreatedEvent(MaintenanceDetail maintenanceDetail): BaseEvent
{
    public MaintenanceDetail MaintenanceDetail { get; } = maintenanceDetail;
}

