namespace Dream.Application.DTOs.V1.Customers;

public class CollectorCustomerDistributionDto
{
    public Guid CustomerId { get; set; }
    public string CustomerName { get; set; } = string.Empty;
    public string CustomerAddress { get; set; } = string.Empty;
    public string CustomerPhone { get; set; } = string.Empty;
    public decimal Balance { get; set; }
    public decimal InstallmentValue { get; set; }
    public DateTime LastPayment { get; set; }
    public string VillageName { get; set; } = string.Empty;

}

