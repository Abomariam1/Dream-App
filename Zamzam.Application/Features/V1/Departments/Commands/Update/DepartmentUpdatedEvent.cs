using Dream.Domain.V1.Common;
using Dream.Domain.V1.Entites;

namespace Dream.Application.Features.V1.Departments.Commands.Update;

public class DepartmentUpdatedEvent(Department department): BaseEvent
{
    public Department Department { get; set; } = department;
}
