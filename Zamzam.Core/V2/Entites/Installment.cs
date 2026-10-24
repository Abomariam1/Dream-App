using Zamzam.Domain.V2.Common;

namespace Zamzam.Domain.V2.Entites;

public class Installment : BaseAuditableEntity
{
    public Guid CustomerInstallmentDetailsId { get; set; }
    public DateTime PayedOn { get; set; }
    public decimal Value { get; set; }
    public string Notes { get; set; } = string.Empty;
    public Guid EmployeeId { get; set; }
    public virtual ProductInstallment CustomerInstallmentDetails { get; set; } = new();
    //=======
    //    public virtual CustomerInstallmentDetails CustomerInstallmentDetails { get; set; } = new();
    //>>>>>>> b5f3aef9a2719c60a83a7fb9a814476f09850f58
    public virtual Employee Employee { get; set; } = new();
}
