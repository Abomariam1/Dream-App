using Zamzam.Domain.V1.Entites;

namespace Zamzam.Application.DTOs.V1;
public class GovernorateDto: DtoBase
{
    public Guid EntityId { get; set; }
    public int GovernorateId { get; set; }
    public string ArabicName { get; set; } = "";
    public string EnglishName { get; set; } = "";
    public int Population { get; set; }
    public decimal Area { get; set; }
    public string Capital { get; set; } = "";
    public string Location { get; set; } = "";

    public static explicit operator GovernorateDto(Governorate? v) => v != null ? new()
    {
        EntityId = v.EntityId,
        GovernorateId = v.Id,
        ArabicName = v.ArabicName,
        EnglishName = v.EnglishName,
        Population = v.Population,
        Area = v.Area,
        Capital = v.Capital,
        Location = v.Location,
        CreatedBy = v.CreatedBy,
        CreatedDate = v.CreatedDate,
        UpdatedBy = v.UpdatedBy,
        UpdatedDate = v.UpdatedDate,
    }
    :
    new();
}

