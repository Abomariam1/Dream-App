namespace Zamzam.Seeding.Models;

public class VillageModel
{
    public int Id { get; set; }
    public string ArabicName { get; set; } = "";
    public string EnglishName { get; set; } = "";
    public int Population { get; set; }
    public string Location { get; set; } = "";
    public decimal Area { get; set; }
    public int CityId { get; set; }
    public Guid CityGuid { get; set; }
    public Guid EntityId { get; set; }
}
