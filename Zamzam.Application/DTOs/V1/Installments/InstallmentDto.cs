using Dream.Domain.V1.Entites;

namespace Dream.Application.DTOs.V1.Installments;

public class InstallmentDto
{
    public Guid Id { get; set; }
    public Guid ProductInstallmentId { get; set; }
    public DateTime PayedOn { get; set; }
    public decimal Value { get; set; }
    public string Notes { get; set; } = string.Empty;
    public string EmployeeName { get; set; } = string.Empty;
    public Guid EmployeeId { get; set; }

    public static explicit operator InstallmentDto(Installment v) => v is not null ? new InstallmentDto
    {
        Id = v.Id,
        ProductInstallmentId = v.ProductInstallmentId,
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

        return Id == other.Id;

    }

    public override int GetHashCode()
    {
        return HashCode.Combine(Id);
    }

}

