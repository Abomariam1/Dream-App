using Dream.Domain.V1.Common;
using Dream.Domain.V1.Types;

namespace Dream.Domain.V1.Entites;

public class ProductCategory : BaseAuditableEntity
{
    public string CategoryName { get; set; } = string.Empty;
    public FilterType FilterType { get; set; }
    public virtual ICollection<Product>? Items { get; set; }

}

