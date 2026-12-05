using Dream.Domain.V1.Common;

namespace Dream.Domain.V1.Entites;

public class Department: BaseAuditableEntity
{
    public string DepName { get; set; } = string.Empty;
    public virtual ICollection<Employee>? Employees { get; }

}
