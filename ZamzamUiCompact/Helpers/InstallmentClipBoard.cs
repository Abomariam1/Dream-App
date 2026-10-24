using ZamzamUiCompact.Models.Lite;

namespace ZamzamUiCompact.Helpers;
public class InstallmentClipBoard
{
    public DateTime PayedOn { get; set; }
    public decimal Value { get; set; }
    public EmployeeLiteModel Employee { get; set; } = new();

    public override bool Equals(object? obj)
    {
        if(obj == null) return false;
        if(ReferenceEquals(this, obj)) return true;
        if(obj is not InstallmentClipBoard other) return false;
        if(ReferenceEquals(this, other)) return true;

        return PayedOn == other.PayedOn
            && Value == other.Value;

    }

    public override int GetHashCode()
    {
        return HashCode.Combine(PayedOn, Value, Employee);
    }

}

