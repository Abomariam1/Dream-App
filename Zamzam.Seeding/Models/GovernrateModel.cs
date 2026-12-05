namespace Zamzam.Seeding.Models;

public class GovernrateModel
{
    public string ArabicName { get; set; } = "";
    public string EnglishName { get; set; } = "";
    public int Population { get; set; }
    public decimal Area { get; set; }
    public string Capital { get; set; } = "";
    public string Location { get; set; } = "";
    public Guid EntityId { get; set; }

}
