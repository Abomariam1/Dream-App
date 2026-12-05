namespace Zamzam.Seeding.Models;

public class CollectorVillageModel
{
    public int Id { get; set; }
    public Guid CollectorGuid { get; set; }
    public Guid VillageGuid { get; set; }
    public int CollectorId { get; set; }
    public int VillageId { get; set; }
}
