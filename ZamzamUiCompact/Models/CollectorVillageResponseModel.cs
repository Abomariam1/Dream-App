using ZamzamUiCompact.Models.Common;

namespace ZamzamUiCompact.Models;

public class CollectorVillageResponseModel : Model
{
    public Guid CollectorId { get; set; }
    public string CollectorName { get; set; } = string.Empty;
    public Guid VillageId { get; set; }
    public string VillageName { get; set; } = string.Empty;
    public int CustomerCount { get; init; }
    public decimal TotalBalance { get; init; }

    public override bool Equals(object? obj)
    {
        if(obj == null) return false;
        if(ReferenceEquals(this, obj)) return true;
        if(obj is not CollectorVillageResponseModel other) return false;
        if(ReferenceEquals(this, other)) return true;

        return CollectorId == other.CollectorId;
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(CollectorId);
    }
}

