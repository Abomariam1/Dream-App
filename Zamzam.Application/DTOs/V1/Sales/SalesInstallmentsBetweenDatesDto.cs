namespace Zamzam.Application.DTOs.V1.Sales;
public class SalesInstallmentsBetweenDatesDto
{
    public string CustomerName { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
    public int ItemsCount { get; set; }
    public string ItemNames { get; set; } = string.Empty;
    public string VillageName { get; set; } = string.Empty;
    public DateTime SalesDate { get; set; }
    public DateTime LastPayment { get; set; }
    public decimal Total { get; set; }
    public decimal Payed { get; set; }
    public decimal Remainnig { get; set; }
    public string DelegateName { get; set; } = string.Empty;
    public string CollectorName { get; set; } = string.Empty;

}
