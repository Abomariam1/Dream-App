using Zamzam.Domain.V1.Common;
using Zamzam.Domain.V1.Entites;

namespace Zamzam.Application.Features.V1.Employees.Commands.Create;

public class EmployeeCreateEvent(Employee employee): BaseEvent
{
    public Employee Employee { get; set; } = employee;
}
