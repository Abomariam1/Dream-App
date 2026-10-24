using Zamzam.Domain.V1.Common;

namespace Zamzam.Domain.V1.Entites;
public class Employee: BaseAuditableEntity
{
    public string Name { get; set; } = string.Empty;
    public string Phone1 { get; set; } = string.Empty;
    public string Phone2 { get; set; } = string.Empty;
    public string Address1 { get; set; } = string.Empty;
    public string Address2 { get; set; } = string.Empty;
    public long NationalId { get; set; }
    public string JobTitel { get; set; } = string.Empty;
    public DateTime HireDate { get; set; }
    public DateTime BirthDate { get; set; }
    public decimal Salary { get; set; }
    public string Qualification { get; set; } = string.Empty;
    public byte[]? Photo { get; set; }
    public bool NotActive { get; set; }
    public int DepartmentId { get; set; }
    public Guid DepartmentGuid { get; set; }
    public int VillageId { get; set; }
    public Guid VillageGuid { get; set; }


    public virtual Department? Department { get; set; }
    public virtual Village? Village { get; set; }
    public virtual ICollection<CollectorVillage>? CollectorVillages { get; set; }
    public virtual ICollection<Order>? Orders { get; set; }
    public virtual ICollection<SalesTeam>? SalesTeams { get; set; }
    public virtual ICollection<Installment>? Installments { get; set; }
    public virtual ICollection<MaintenanceDetail>? MaintenanceDetails { get; set; }
}
