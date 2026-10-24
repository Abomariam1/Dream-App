namespace ZamzamUiCompact.Models;

public class InstallmentModel : Model
{
    public int InstallmentId { get; set; }
    public int CustomerInstallmentId { get; set; }
    public string CustomerName { get; set; } = string.Empty;
    public string CustomerPhone { get; set; } = string.Empty;
    public DateTime PayedOn { get; set; }
    public decimal Value { get; set; }
    public decimal Balance { get; set; }
    public decimal InstallmentValue { get; set; }
    public string Notes { get; set; } = string.Empty;
    public string EmployeeName { get; set; } = string.Empty;
    public int EmployeeId { get; set; }
    public int VillageId { get; set; }
    public string VillageName { get; set; } = string.Empty;

    public override bool Equals(object? obj)
    {
        if(obj == null) return false;
        if(ReferenceEquals(this, obj)) return true;
        if(obj is not InstallmentModel other) return false;
        if(ReferenceEquals(this, other)) return true;

        return CustomerInstallmentId == other.CustomerInstallmentId
            && InstallmentId == other.InstallmentId;

    }

    public override int GetHashCode()
    {
        return HashCode.Combine(InstallmentId, CustomerInstallmentId, CustomerName, PayedOn, Value, Notes, EmployeeName);
    }
}

