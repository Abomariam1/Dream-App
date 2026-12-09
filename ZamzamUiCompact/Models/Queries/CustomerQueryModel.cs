using ZamzamUiCompact.Models.Common;

namespace ZamzamUiCompact.Models.Queries;

public class CustomerQueryModel : Model
{
    public Guid CustomerId { get; set; }
    public string CustomerName { get; set; } = "عميل افتراضي";
    public string Phone { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
    public long NationalCardId { get; set; } = 0;
    public string Notes { get; set; } = string.Empty;
    public bool? IsProplem { get; set; } = false;
    public bool? IsBlackList { get; set; } = false;
    public Guid VillageId { get; set; }
    public string VillageName { get; set; } = string.Empty;

    public override bool Equals(object? obj)
    {
        if(obj == null) return false;
        if(ReferenceEquals(this, obj)) return true;
        if(obj is not CustomerQueryModel other) return false;
        if(ReferenceEquals(this, other)) return true;

        return CustomerName == other.CustomerName
            && Phone == other.Phone
            && Address == other.Address
            && CustomerId == other.CustomerId
            && VillageId == other.VillageId
            && VillageName == other.VillageName;
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(CustomerId, Phone, Address, VillageId, VillageName);
    }
}

