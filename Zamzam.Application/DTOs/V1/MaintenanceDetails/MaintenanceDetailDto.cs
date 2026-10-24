using Zamzam.Domain.V1.Entites;

namespace Zamzam.Application.DTOs.V1.MaintenanceDetails;
public class MaintenanceDetailDto
{
    public Guid EntityId { get; set; }
    public int MaintenanceId { get; set; }
    public int CustomerId { get; set; }
    public int CandleId { get; set; }
    public int Quantity { get; set; }
    public decimal Price { get; set; }
    public DateTime MaintenanceDate { get; set; }
    public int EmployeeId { get; set; }

    public static explicit operator MaintenanceDetailDto(MaintenanceDetail v) => new()
    {
        EntityId = v.EntityId,
        MaintenanceId = v.MaintenanceId,
        CustomerId = v.CustomerId,
        CandleId = v.CandleId,
        Quantity = v.Quantity,
        Price = v.Price,
        MaintenanceDate = v.MaintenanceDate,
        EmployeeId = v.EmployeeId,
    };
}

