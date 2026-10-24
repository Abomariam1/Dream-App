using Zamzam.Domain.V1.Common;
using Zamzam.Domain.V1.Entites;

namespace Zamzam.Application.Features.V1.Employees.Commands.Update
{
    public class EmployeeUpdateEvent(Employee employee): BaseEvent
    {
        public Employee Employee { get; } = employee;
    }
}
