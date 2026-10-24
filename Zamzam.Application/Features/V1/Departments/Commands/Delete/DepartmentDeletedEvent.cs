using Zamzam.Domain.V1.Common;
using Zamzam.Domain.V1.Entites;

namespace Zamzam.Application.Features.V1.Departments.Commands.Delete
{
    public class DepartmentDeletedEvent(Department department): BaseEvent
    {
        public Department Department { get; } = department;
    }
}
