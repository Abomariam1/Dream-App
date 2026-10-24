using Zamzam.Domain.V2.Common;

namespace Zamzam.Domain.V2.Entites;
public class Village: BaseAuditableEntity
{
    public string ArabicName { get; set; } = "";
    public string EnglishName { get; set; } = "";
    public int Population { get; set; }
    public decimal Area { get; set; }
    public string Location { get; set; } = "";
    public int PostalCode { get; set; }
    public Guid CityId { get; set; }
    public virtual City? City { get; set; }
    public virtual ICollection<CollectorVillage>? CollectorVillages { get; set; }
    public virtual ICollection<Customer>? Customers { get; set; }
    public virtual ICollection<Employee>? Employees { get; set; }

}

