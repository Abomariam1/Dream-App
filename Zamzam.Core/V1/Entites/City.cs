using Dream.Domain.V1.Common;

namespace Dream.Domain.V1.Entites;

public class City : BaseAuditableEntity
{
    public string ArabicName { get; set; } = "";
    public string EnglishName { get; set; } = "";
    public int Population { get; set; }
    public string Capital { get; set; } = "";
    public decimal Area { get; set; }
    public string Location { get; set; } = "";
    public Guid GovernorateId { get; set; }
    public virtual Governorate? Governorate { get; set; } = new();
    public virtual ICollection<Village>? Villages { get; set; } = [];

}

