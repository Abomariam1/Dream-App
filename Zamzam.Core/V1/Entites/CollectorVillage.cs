using Dream.Domain.V1.Common;

namespace Dream.Domain.V1.Entites;

public class CollectorVillage : BaseAuditableEntity
{
    public Guid CollectorId { get; set; }
    public Guid VillageId { get; set; }
    public virtual Employee? Employee { get; set; }
    public virtual Village? Village { get; set; }
}

