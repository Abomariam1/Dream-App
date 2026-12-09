using ZamzamUiCompact.Models.Common;

namespace ZamzamUiCompact.Models;

public class InstallmentModel : Model
{
    public Guid ProductInstallmentId { get; set; }
    public string CustomerName { get; set; } = string.Empty;
    public string CustomerPhone { get; set; } = string.Empty;
    public DateTime PayedOn { get; set; }
    public decimal Value { get; set; }
    public decimal Balance { get; set; }
    public decimal InstallmentValue { get; set; }
    public string Notes { get; set; } = string.Empty;
    public Guid EmployeeId { get; set; }
    public string EmployeeName { get; set; } = string.Empty;
    public Guid VillageId { get; set; }
    public string VillageName { get; set; } = string.Empty;

    public override bool Equals(object? obj)
    {
        if(obj == null) return false;
        if(ReferenceEquals(this, obj)) return true;
        if(obj is not InstallmentModel other) return false;
        if(ReferenceEquals(this, other)) return true;

        return Id == other.Id;

    }

    public override int GetHashCode()
    {
        return HashCode.Combine(Id);
    }
}

