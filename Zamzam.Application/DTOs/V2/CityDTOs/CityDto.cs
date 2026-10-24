using Zamzam.Domain.V2.Entites;

namespace Zamzam.Application.DTOs.V2.CityDTOs;

public class CityDto : DtoBase
{
    public string ArabicName { get; set; } = "";
    public string EnglishName { get; set; } = "";
    public string Capital { get; set; } = "";
    public int Population { get; set; }
    public decimal Area { get; set; }
    public string Location { get; set; } = "";
    public Guid GovernorateId { get; set; }
    public Guid CreatedBy { get; set; } = Guid.Empty;

    public static explicit operator CityDto(City city) => city != null ? new CityDto
    {
        ArabicName = city.ArabicName,
        Area = city.Area,
        Capital = city.Capital,
        CreatedBy = city.CreatedBy ?? Guid.Empty,
        CreatedDate = city.CreatedDate,
        EnglishName = city.EnglishName,
        GovernorateId = city.GovernorateId,
        Location = city.Location,
        Population = city.Population,
        UpdatedBy = city.UpdatedBy ?? Guid.Empty,
        UpdatedDate = city.UpdatedDate
    } :
        new CityDto();
}
