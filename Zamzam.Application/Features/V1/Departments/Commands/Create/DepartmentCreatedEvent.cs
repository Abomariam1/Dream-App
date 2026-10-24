using MediatR;
using Zamzam.Domain.V1.Common;
using Zamzam.Domain.V1.Entites;

namespace Zamzam.Application.Features.V1.Departments.Commands.Create;

public class DepartmentCreatedEvent(Department department): BaseEvent
{
    public Department Department = department;
}
internal sealed class DepartmentCreatedEventHandler: INotificationHandler<DepartmentCreatedEvent>
{
    public Task Handle(DepartmentCreatedEvent notification, CancellationToken cancellationToken)
    {
        return Task.CompletedTask;
    }
}