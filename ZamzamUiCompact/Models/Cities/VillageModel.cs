namespace ZamzamUiCompact.Models.Cities;
public class VillageModel: Model
{
    public int VillageId { get; set; }
    public string ArabicName { get; set; } = "";
    public string EnglishName { get; set; } = "";
    public int PostalCode { get; set; }
    public int Population { get; set; }
    public decimal Area { get; set; }
    public string Location { get; set; } = "";
    public int CityId { get; set; }
    public CityModel? City { get; set; } = new();

    public override bool Equals(object? obj)
    {
        if(obj == null) return false;
        if(ReferenceEquals(this, obj)) return true;
        if(obj is not VillageModel other) return false;
        if(ReferenceEquals(this, other)) return true;

        return CityId == other.CityId
            && ArabicName == other.ArabicName
            && VillageId == other.VillageId;

    }

    public override int GetHashCode()
    {
        return HashCode.Combine(VillageId, ArabicName, EnglishName, PostalCode, Population, Area, CityId);
    }
}

