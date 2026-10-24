using Zamzam.Domain.V1.Common;
using Zamzam.Domain.V1.Entites;

namespace Zamzam.Application.Features.V1.Departments.Commands.Update;

public class DepartmentUpdatedEvent(Department department): BaseEvent
{
    public Department Department { get; set; } = department;
}
