namespace Zamzam.Domain.V2.Entites;

public class ReturnSaleOrder : Order
{
    public string ReasonForReturn { get; set; } = string.Empty;
    public Guid ContractId { get; set; }
    public Guid CustomerId { get; set; }
    public Customer? Customer { get; set; }
    public SaleOrder? SaleOrder { get; set; }
}
