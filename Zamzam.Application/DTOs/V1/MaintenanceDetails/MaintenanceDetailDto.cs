using Dream.Domain.V1.Entites;

namespace Dream.Application.DTOs.V1.MaintenanceDetails;

public class MaintenanceDetailDto
{
    public Guid MaintenanceId { get; set; }
    public Guid CustomerId { get; set; }
    public Guid CandleId { get; set; }
    public int Quantity { get; set; }
    public decimal Price { get; set; }
    public DateTime MaintenanceDate { get; set; }
    public Guid EmployeeId { get; set; }

    public static explicit operator MaintenanceDetailDto(MaintenanceDetail v) => new()
    {
        MaintenanceId = v.MaintenanceId,
        CustomerId = v.CustomerId,
        CandleId = v.CandleId,
        Quantity = v.Quantity,
        Price = v.Price,
        MaintenanceDate = v.MaintenanceDate,
        EmployeeId = v.EmployeeId,
    };
}

