using Zamzam.Domain.V1.Entites;

namespace Zamzam.Application.DTOs.V1;

public class CityDto : DtoBase
{
    public Guid EntityId { get; set; }
    public int CityId { get; set; }
    public string ArabicName { get; set; } = "";
    public string EnglishName { get; set; } = "";
    public string Capital { get; set; } = "";
    public int Population { get; set; }
    public decimal Area { get; set; }
    public string Location { get; set; } = "";
    public int GovernorateId { get; set; }
    public virtual GovernorateDto Governorate { get; set; } = new();
    public virtual List<VillageDto>? Villages { get; set; } = [];

    public static explicit operator CityDto(City? v) => v != null ? new()
    {
        EntityId = v.EntityId,
        CityId = v.Id,
        ArabicName = v.ArabicName,
        EnglishName = v.EnglishName,
        Population = v.Population,
        Area = v.Area,
        Location = v.Location,
        Capital = v.Capital,
        GovernorateId = v.GovernorateId,
        CreatedBy = v.CreatedBy,
        CreatedDate = v.CreatedDate,
        UpdatedBy = v.UpdatedBy,
        UpdatedDate = v.UpdatedDate,
        Governorate = (GovernorateDto)v.Governorate ?? new(),
        Villages = v.Villages as List<VillageDto> ?? [],
    }
    : new();

}

