using Dream.Domain.V1.Entites;

namespace Dream.Application.DTOs.V1;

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

