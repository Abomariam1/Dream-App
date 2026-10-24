namespace ZamzamUiCompact.Models.Cities;
public class GovernorateModel: Model
{
    public int GovernorateId { get; set; }
    public string ArabicName { get; set; } = "";
    public string EnglishName { get; set; } = "";
    public int Population { get; set; }
    public decimal Area { get; set; }
    public string Capital { get; set; } = "";
    public string Location { get; set; } = "";
    public List<CityModel> Cities { get; set; } = [];
}


