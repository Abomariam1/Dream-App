namespace Zamzam.Seeding.Models.Orders;

public class VillageOrderModel
{
    public Guid VillageId { get; set; }
    public string ArabicName { get; set; } = "";
    public string EnglishName { get; set; } = "";
    public int PostalCode { get; set; }
    public int Population { get; set; }
    public decimal Area { get; set; }
    public string Location { get; set; } = "";
    public Guid CityId { get; set; }

}
