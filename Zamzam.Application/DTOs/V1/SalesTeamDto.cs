namespace Dream.Application.DTOs.V1;

public class SalesTeamDto
{
    public Guid OrderId { get; set; }
    public Guid EmployeeId { get; set; }
    public string? SaleName { get; set; }
}

