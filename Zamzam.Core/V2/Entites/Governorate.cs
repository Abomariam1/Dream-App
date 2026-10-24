using Zamzam.Domain.V2.Common;

namespace Zamzam.Domain.V2.Entites;
public class Governorate: BaseAuditableEntity
{
    public string ArabicName { get; set; } = "";
    public string EnglishName { get; set; } = "";
    public int Population { get; set; }
    public decimal Area { get; set; }
    public string Capital { get; set; } = "";
    public string Location { get; set; } = "";
    public virtual ICollection<City>? Cities { get; set; } = [];
}

