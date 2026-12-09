using ZamzamUiCompact.Models.Common;

namespace ZamzamUiCompact.Models.Lite;

public class EmployeeLiteModel : Model
{
    public Guid EmployeeId { get; set; }
    public string EmployeeName { get; set; } = string.Empty;
    public Guid DepartmentId { get; set; }

    public override bool Equals(object? obj)
    {
        if(obj == null) return false;
        if(ReferenceEquals(this, obj)) return true;
        if(obj is not EmployeeLiteModel other) return false;
        if(ReferenceEquals(this, other)) return true;

        return EmployeeId == other.EmployeeId
            && DepartmentId == other.DepartmentId;

    }

    public override int GetHashCode()
    {
        return HashCode.Combine(EmployeeId, EmployeeName, DepartmentId);
    }
}

