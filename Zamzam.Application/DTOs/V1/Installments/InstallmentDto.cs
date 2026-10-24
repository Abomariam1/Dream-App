using Zamzam.Domain.V1.Entites;

namespace Zamzam.Application.DTOs.V1.Installments;
public class InstallmentDto
{
    public Guid EntityId { get; set; }
    public int InstallmentId { get; set; }
    public int CustomerInstallmentId { get; set; }
    public DateTime PayedOn { get; set; }
    public decimal Value { get; set; }
    public string Notes { get; set; } = string.Empty;
    public string EmployeeName { get; set; } = string.Empty;
    public int EmployeeId { get; set; }

    public static explicit operator InstallmentDto(Installment v) => v is not null ? new InstallmentDto
    {
        EntityId = v.EntityId,
        InstallmentId = v.Id,
        CustomerInstallmentId = v.CustomerInstallmentId,
        PayedOn = v.PayedOn,
        Value = v.Value,
        Notes = v.Notes,
        EmployeeName = v.Employee != null ? v.Employee.Name : "", // Handle potential null reference
        EmployeeId = v.EmployeeId // Handle potential null reference
    }
    : new InstallmentDto();

    public override bool Equals(object? obj)
    {
        if(obj == null) return false;
        if(ReferenceEquals(this, obj)) return true;
        if(obj is not InstallmentDto other) return false;
        if(ReferenceEquals(this, other)) return true;

        return CustomerInstallmentId == other.CustomerInstallmentId
            && PayedOn == other.PayedOn
            && Value == other.Value
            && EmployeeId == other.EmployeeId;

    }


    public override int GetHashCode()
    {
        return HashCode.Combine(CustomerInstallmentId, PayedOn, Value, EmployeeId, CustomerInstallmentId);
    }

}

