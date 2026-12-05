namespace Dream.Domain.V1.Entites;

public class ReturnSaleOrder : Order
{
    public string ReasonForReturn { get; set; } = string.Empty;
    public Guid ContractId { get; set; }
    public Guid CustomerId { get; set; }
    public Customer? Customer { get; set; }
}
