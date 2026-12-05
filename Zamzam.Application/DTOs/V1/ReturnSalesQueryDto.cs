namespace Dream.Application.DTOs.V1;

public class ReturnSalesQueryDto
{
    public Guid CustomerId { get; set; }
    public string CustomerName { get; set; } = string.Empty;
    public Guid VillageId { get; set; }
    public string VillageName { get; set; } = string.Empty;
    public DateTime ReturnDate { get; set; }
    public string ResoneForReturn { get; set; } = string.Empty;
    public Guid RecipientId { get; set; }
    public string RecipientName { get; set; } = string.Empty;
    public Guid RepresentativeId { get; set; }
    public string RepresentativeName { get; set; } = string.Empty;
    public Guid ProductId { get; set; }
    public string ProductName { get; set; } = string.Empty;

}
