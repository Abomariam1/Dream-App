using MediatR;
using Dream.Domain.V1.Common;
using Dream.Domain.V1.Entites;

namespace Dream.Application.Features.V1.Departments.Commands.Create;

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