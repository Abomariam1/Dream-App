using Zamzam.Domain.V2.Common;

namespace Zamzam.Domain.V2.Entites;

public class Department: BaseAuditableEntity
{
    public string DepName { get; set; } = string.Empty;
    public virtual ICollection<Employee>? Employees { get; }

}
