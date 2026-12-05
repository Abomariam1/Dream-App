using Dream.Domain.V2.Common;
using Dream.Domain.V2.Types;

namespace Dream.Domain.V2.Entites;

public class ProductCategory : BaseAuditableEntity
{
    public string CategoryName { get; set; } = string.Empty;
    public FilterType FilterType { get; set; }
    public virtual ICollection<Product>? Items { get; set; }

}

