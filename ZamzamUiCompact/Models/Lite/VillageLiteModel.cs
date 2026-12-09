using ZamzamUiCompact.Models.Common;

namespace ZamzamUiCompact.Models.Lite;

public class VillageLiteModel : Model
{
    public Guid VillageId { get; set; }
    public string VillageName { get; set; } = string.Empty;
    public Guid CityId { get; set; }
    public int CustomerCount { get; init; }
    public decimal TotalBalance { get; init; }

    public override bool Equals(object? obj)
    {
        if(obj == null) return false;
        if(ReferenceEquals(this, obj)) return true;
        if(obj is not VillageLiteModel other) return false;
        if(ReferenceEquals(this, other)) return true;

        return VillageId == other.VillageId
            && VillageName == other.VillageName
            && CityId == other.CityId;
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(VillageId, VillageName, CityId);
    }
}

