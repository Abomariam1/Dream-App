namespace Zamzam.Seeding.Models;

public class CityModel
{
    public int Id { get; set; }

    public string ArabicName { get; set; } = "";
    public string EnglishName { get; set; } = "";
    public int Population { get; set; }
    public string Capital { get; set; } = "";
    public decimal Area { get; set; }
    public string Location { get; set; } = "";
    public int GovernorateId { get; set; }
    public Guid EntityId { get; set; }
    public Guid GovernorateGuid { get; set; }

}
