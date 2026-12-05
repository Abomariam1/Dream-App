namespace Dream.Application.DTOs.V1;

public class VillageLiteDto
{
    public Guid VillageId { get; set; }
    public string VillageName { get; set; } = string.Empty;
    public Guid CityId { get; set; }
}

