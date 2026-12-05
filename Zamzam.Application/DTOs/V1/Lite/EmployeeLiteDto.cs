using Dream.Domain.V1.Entites;

namespace Dream.Application.DTOs.V1.Lite;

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

