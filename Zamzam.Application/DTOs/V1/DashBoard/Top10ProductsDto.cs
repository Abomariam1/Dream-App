namespace Zamzam.Application.DTOs.V1.DashBoard;

public class Top10ProductsDto : DtoBase
{
    public string ProductName { get; set; } = string.Empty;
    public int QuantitySold { get; set; }
}
