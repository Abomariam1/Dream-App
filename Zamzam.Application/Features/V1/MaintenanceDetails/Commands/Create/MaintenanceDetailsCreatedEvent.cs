using Zamzam.Domain.V1.Common;
using Zamzam.Domain.V1.Entites;

namespace Zamzam.Application.Features.V1.MaintenanceDetails.Commands.Create;
public class MaintenanceDetailsCreatedEvent(MaintenanceDetail maintenanceDetail): BaseEvent
{
    public MaintenanceDetail MaintenanceDetail { get; } = maintenanceDetail;
}

