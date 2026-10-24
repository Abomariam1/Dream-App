using Zamzam.Domain.V2.Entites;

namespace Zamzam.Application.DTOs.V2.Villages;

public class VillageDto : DtoBase
{
    public Guid VillageId { get; set; }
    public string ArabicName { get; set; } = "";
    public string EnglishName { get; set; } = "";
    public int PostalCode { get; set; }
    public int Population { get; set; }
    public decimal Area { get; set; }
    public string Location { get; set; } = "";
    public Guid CityId { get; set; }

    public static explicit operator VillageDto(Village? v) => v == null ? new VillageDto()
        : new()
        {
            VillageId = v.Id,
            ArabicName = v.ArabicName,
            EnglishName = v.EnglishName,
            PostalCode = v.PostalCode,
            Population = v.Population,
            Area = v.Area,
            Location = v.Location,
            CityId = v.CityId,
            CreatedBy = v.CreatedBy,
            CreatedDate = v.CreatedDate,
            UpdatedBy = v.UpdatedBy,
            UpdatedDate = v.UpdatedDate,
        };
}