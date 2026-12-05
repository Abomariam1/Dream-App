using Dream.Domain.V1.Common;
using Dream.Domain.V1.Entites;

namespace Dream.Application.Features.V1.Employees.Commands.Create;

public class EmployeeCreateEvent(Employee employee): BaseEvent
{
    public Employee Employee { get; set; } = employee;
}
