using ZamzamUiCompact.Models.Common;

namespace ZamzamUiCompact.Models.Customers;

public class CustomerLiteModel : Model
{
    public Guid CustomerId { get; set; }
    public string CustomerName { get; set; } = string.Empty;

    public override bool Equals(object? obj)
    {
        if(obj == null) return false;
        if(ReferenceEquals(this, obj)) return true;
        if(obj is not CustomerLiteModel other) return false;
        if(ReferenceEquals(this, other)) return true;

        return CustomerId == other.CustomerId
            && CustomerName == other.CustomerName;

    }

    public override int GetHashCode()
    {
        return HashCode.Combine(CustomerId, CustomerName);
    }
}

