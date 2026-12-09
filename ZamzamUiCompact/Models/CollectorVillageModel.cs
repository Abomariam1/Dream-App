using ZamzamUiCompact.Models.Common;

namespace ZamzamUiCompact.Models;

public class CollectorVillageModel : Model
{
    public Guid CollectorId { get; set; }
    public Guid VillageId { get; set; }
    public Guid CreatedBy { get; set; } = Guid.Empty;

    public override bool Equals(object? obj)
    {
        if(obj == null) return false;
        if(ReferenceEquals(this, obj)) return true;
        if(obj is not CollectorVillageModel other) return false;
        if(ReferenceEquals(this, other)) return true;

        return VillageId == other.VillageId
            && CollectorId == other.CollectorId;
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(CollectorId, VillageId);
    }
}

