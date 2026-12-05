namespace Dream.Application.DTOs.V1.Sales;

public class SalesRepresintativesItemsDto
{
    public Guid ProductId { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public int ProductCount { get; set; }
}

