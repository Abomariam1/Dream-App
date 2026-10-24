using Zamzam.Domain.V1.Entites;

namespace Zamzam.Application.DTOs.V1;

public class CollectorVillageDto
{
    public Guid EntityId { get; set; }
    public int CollectorId { get; set; }
    public int VillageId { get; set; }

    public static explicit operator CollectorVillageDto(CollectorVillage v) => v is null ? new CollectorVillageDto() : new CollectorVillageDto()
    {
        EntityId = v.EntityId,
        CollectorId = v.CollectorId,
        VillageId = v.VillageId
    };
}

