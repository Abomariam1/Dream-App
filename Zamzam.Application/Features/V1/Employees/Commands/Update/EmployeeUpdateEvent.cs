using Dream.Domain.V1.Common;
using Dream.Domain.V1.Entites;

namespace Dream.Application.Features.V1.Employees.Commands.Update
{
    public class EmployeeUpdateEvent(Employee employee): BaseEvent
    {
        public Employee Employee { get; } = employee;
    }
}
