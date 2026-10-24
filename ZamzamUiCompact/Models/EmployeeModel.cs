namespace ZamzamUiCompact.Models;

public class EmployeeModel: Model
{
    public int EmployeeId { get; set; }
    public string EmployeeName { get; set; } = string.Empty;
    public string Phone1 { get; set; } = string.Empty;
    public string Phone2 { get; set; } = string.Empty;
    public string Address1 { get; set; } = string.Empty;
    public string Address2 { get; set; } = string.Empty;
    public long NationalId { get; set; }
    public string JobTitel { get; set; } = string.Empty;
    public DateTime HireDate { get; set; }
    public DateTime BirthDate { get; set; }
    public decimal Salary { get; set; }
    public string? Qualification { get; set; } = string.Empty;
    public string? Photo { get; set; }
    public bool IsActive { get; set; }
    public int DepartmentId { get; set; }
    public int VillageId { get; set; }
    public string? CreatedBy { get; set; }
    public DepartmentModel? Department { get; set; }

    public override int GetHashCode()
    {
        int hashCode = 23;
        hashCode = (hashCode * 19) + EmployeeId.GetHashCode();
        hashCode = (hashCode * 19) + EmployeeName.GetHashCode();
        hashCode = (hashCode * 19) + Phone1.GetHashCode();
        hashCode = (hashCode * 19) + Phone2.GetHashCode();
        hashCode = (hashCode * 19) + Address1.GetHashCode();
        hashCode = (hashCode * 19) + Address2.GetHashCode();
        hashCode = (hashCode * 19) + NationalId.GetHashCode();
        hashCode = (hashCode * 19) + JobTitel.GetHashCode();
        hashCode = (hashCode * 19) + HireDate.GetHashCode();
        hashCode = (hashCode * 19) + BirthDate.GetHashCode();
        hashCode = (hashCode * 19) + Salary.GetHashCode();
        hashCode = (hashCode * 19) + Qualification?.GetHashCode() ?? 0;
        hashCode = (hashCode * 19) + Photo?.GetHashCode() ?? 0;
        return hashCode;
    }
}
