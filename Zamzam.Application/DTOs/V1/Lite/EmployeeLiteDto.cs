using Zamzam.Domain.V1.Entites;

namespace Zamzam.Application.DTOs.V1.Lite;
public class EmployeeLiteDto
{
    public int EmployeeId { get; set; }
    public string EmployeeName { get; set; } = string.Empty;
    public int DepartmentId { get; set; }


    public static explicit operator EmployeeLiteDto(Employee v) => v == null ? new() :
        new()
        {
            EmployeeId = v.Id,
            EmployeeName = v.Name,
            DepartmentId = v.DepartmentId,
        };
}

