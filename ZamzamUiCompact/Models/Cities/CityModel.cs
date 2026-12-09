using ZamzamUiCompact.Models.Common;

namespace ZamzamUiCompact.Models.Cities;

public class CityModel : Model
{
    public Guid CityId { get; set; }
    public string ArabicName { get; set; } = "";
    public string EnglishName { get; set; } = "";
    public string Capital { get; set; } = "";
    public int Population { get; set; }
    public decimal Area { get; set; }
    public string Location { get; set; } = "";
    public Guid GovernorateId { get; set; }
    public GovernorateModel? Governorate { get; set; } = new();
    public List<VillageModel>? Villages { get; set; } = [];

    public override bool Equals(object? obj)
    {
        if(obj == null) return false;
        if(ReferenceEquals(this, obj)) return true;
        if(obj is not CityModel other) return false;
        if(ReferenceEquals(this, other)) return true;

        return CityId == other.CityId
            && ArabicName == other.ArabicName
            && GovernorateId == other.GovernorateId;

    }
    public override int GetHashCode()
    {
        return HashCode.Combine(CityId, ArabicName, EnglishName, Capital, Population, Area, Location, GovernorateId);
    }
}

