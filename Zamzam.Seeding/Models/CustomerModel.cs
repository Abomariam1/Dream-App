namespace Zamzam.Seeding.Models;

public class CustomerModel
{
    public int Id { get; set; }
    public Guid EntityId { get; set; }
    public string Name { get; set; }
    public string Phone1 { get; set; }
    public string Phone2 { get; set; }
    public string Address1 { get; set; }
    public string Address2 { get; set; }
    public long NationalCardId { get; set; }
    public string Notes { get; set; }
    public int VillageId { get; set; }
    public Guid VillageGuid { get; set; }
}
