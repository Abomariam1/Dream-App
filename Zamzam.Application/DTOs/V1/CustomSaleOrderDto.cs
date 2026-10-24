namespace Zamzam.Application.DTOs.V1;
public class CustomSaleOrderDto
{
    public string CustomerName { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
    public string Areas { get; set; } = string.Empty;
    public DateTime OrderDate { get; set; } = DateTime.Now;
    public decimal TotalPrice { get; set; }
    public decimal Payed { get; set; }
    public decimal Remanning { get; set; }
    public string EmployeeSeller { get; set; } = string.Empty;
}

