using Zamzam.Domain.V1.Common;

namespace Zamzam.Domain.V1.Entites;
public class CollectorVillage: BaseAuditableEntity
{
    public int CollectorId { get; set; }
    public Guid CollectorGuid { get; set; }
    public int VillageId { get; set; }
    public Guid VillageGuid { get; set; }
    public virtual Employee? Employee { get; set; }
    public virtual Village? Village { get; set; }
}

