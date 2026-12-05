namespace Dream.Domain.V1.Entites;

public class SaleOrder : Order
{
    public Guid CustomerId { get; set; }
    public bool IsReturned { get; set; } = false;
    public virtual Customer? Customer { get; set; }
    public virtual ICollection<SalesTeam>? SalesTeams { get; set; }

}
