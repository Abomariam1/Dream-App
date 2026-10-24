namespace Zamzam.Domain.V1.Entites;

public class ReturnSaleOrder: Order
{
    public string ReasonForReturn { get; set; } = string.Empty;
    public int ContractId { get; set; }
    public int CustomerId { get; set; }
    public Guid CustomerGuid { get; set; }
    public Customer? Customer { get; set; }
}
