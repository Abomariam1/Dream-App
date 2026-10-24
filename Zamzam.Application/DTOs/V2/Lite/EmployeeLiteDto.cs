using Zamzam.Domain.V2.Entites;

namespace Zamzam.Application.DTOs.V2.Lite;

public class EmployeeLiteDto
{
    public Guid EmployeeId { get; set; }
    public string EmployeeName { get; set; } = string.Empty;
    public Guid DepartmentId { get; set; }


    public static explicit operator EmployeeLiteDto(Employee v) => v == null ? new() :
        new()
        {
            EmployeeId = v.Id,
            EmployeeName = v.Name,
            DepartmentId = v.DepartmentId,
        };
}

