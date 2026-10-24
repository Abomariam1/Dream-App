using Zamzam.Domain.V1.Common;

namespace Zamzam.Domain.V1.Entites;

public class SlaveTable : BaseAuditableEntity
{
    public string Name { get; set; } = "";
    public int FkId { get; set; }
    public Guid MasterId { get; set; }
    public virtual MasterTable? Master { get; set; }

}
