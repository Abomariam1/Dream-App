using Zamzam.Domain.V1.Common;
using Zamzam.Domain.V1.Types;

namespace Zamzam.Domain.V1.Entites;
public class ItemCategory: BaseAuditableEntity
{
    public string CategoryName { get; set; } = string.Empty;
    public FilterType FilterType { get; set; }
    public virtual ICollection<Item>? Items { get; set; }

}

