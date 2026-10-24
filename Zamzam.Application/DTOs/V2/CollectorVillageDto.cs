using Zamzam.Domain.V2.Entites;

namespace Zamzam.Application.DTOs.V2;

public class CollectorVillageDto
{
    public Guid CollectorId { get; set; }
    public Guid VillageId { get; set; }

    public static explicit operator CollectorVillageDto(CollectorVillage v) => v is null ? new CollectorVillageDto() : new CollectorVillageDto()
    {
        CollectorId = v.CollectorId,
        VillageId = v.VillageId
    };
}

