using MediatR;
using Zamzam.Application.Interfaces.Repositories;
using Zamzam.Domain.V1.Entites;

namespace Zamzam.Application.Features.V1.Maintainences.Commands.Create.Handler;

public class MaintenanceCreatedEventHandler(IUnitOfWork unitOfWork) : INotificationHandler<MaintenanceCreatedEvent>
{
    public Task Handle(MaintenanceCreatedEvent notification, CancellationToken cancellationToken)
    {
        if(notification.Maintenance is not null && notification.Maintenance is ICollection<Maintenance> maintenances)
        {
            foreach(var maintenance in maintenances)
            {
                // Perform any necessary operations with the maintenance object
                // For example, you might want to update some properties or save it to the database
                unitOfWork.Repository<Maintenance>().Update(maintenance);
            }
        }
        return Task.CompletedTask;
    }
}
