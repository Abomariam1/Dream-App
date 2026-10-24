using Zamzam.Domain.V1.Entites;

namespace Zamzam.Application.DTOs.V1;
public class VillageDto: DtoBase
{
    public int VillageId { get; set; }
    public Guid VillageGuid { get; set; }
    public string ArabicName { get; set; } = "";
    public string EnglishName { get; set; } = "";
    public int PostalCode { get; set; }
    public int Population { get; set; }
    public decimal Area { get; set; }
    public string Location { get; set; } = "";
    public int CityId { get; set; }
    public Guid CityGuid { get; set; }
    public CityDto? City { get; set; } = new();

    public static explicit operator VillageDto(Village? v) => v == null ? new VillageDto()
        : new()
        {
            VillageId = v.Id,
            VillageGuid = v.EntityId,
            ArabicName = v.ArabicName,
            EnglishName = v.EnglishName,
            PostalCode = v.PostalCode,
            Population = v.Population,
            Area = v.Area,
            Location = v.Location,
            CityId = v.CityId,
            CityGuid = v.CityGuid,
            CreatedBy = v.CreatedBy,
            CreatedDate = v.CreatedDate,
            UpdatedBy = v.UpdatedBy,
            UpdatedDate = v.UpdatedDate,
            City = (CityDto)v.City,
        };
}