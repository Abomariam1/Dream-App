namespace ZamzamUiCompact.Models;
public class CollectorVillageModel: Model
{
    public int CollectorId { get; set; }
    public int VillageId { get; set; }
    public string CreatedBy { get; set; } = string.Empty;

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

