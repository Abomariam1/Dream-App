namespace Zamzam.Application.DTOs.V2.Lite;

public class CustomerInstallmentLiteDto
{
    public string Villagename { get; set; } = string.Empty;
    public string CityName { get; set; } = string.Empty;
    public string CustomerName { get; set; } = string.Empty;
    public decimal Balance { get; set; }
}
