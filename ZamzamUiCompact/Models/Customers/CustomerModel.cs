using ZamzamUiCompact.Models.Common;

namespace ZamzamUiCompact.Models.Customers;

public class CustomerModel : Model
{
    public Guid CustomerId { get; set; }
    public string CustomerName { get; set; } = string.Empty;
    public string? Phone1 { get; set; } = string.Empty;
    public string? Phone2 { get; set; } = string.Empty;
    public string? Address1 { get; set; } = string.Empty;
    public string? Address2 { get; set; } = string.Empty;
    public long NationalCardId { get; set; } = 0;
    public string? Notes { get; set; } = string.Empty;
    public bool? IsProplem { get; set; } = false;
    public bool? IsBlackList { get; set; } = false;
    public Guid VillageId { get; set; }
    public virtual VillageModel Village { get; set; } = new();

    public override bool Equals(object? obj)
    {
        if(obj == null) return false;
        if(ReferenceEquals(this, obj)) return true;
        if(obj is not CustomerModel other) return false;
        if(ReferenceEquals(this, other)) return true;

        return CustomerId == other.CustomerId
            && CustomerName == other.CustomerName
            && Phone1 == other.Phone1
            && Phone2 == other.CustomerName
            && Address1 == other.Address1
            && Notes == other.Notes
            && IsProplem == other.IsProplem
            && IsBlackList == other.IsBlackList
            && VillageId == other.VillageId;

    }
    public override int GetHashCode() =>
        HashCode.Combine(CustomerId, CustomerName, Phone1, Phone2, Address1, NationalCardId, Notes, VillageId);

}
