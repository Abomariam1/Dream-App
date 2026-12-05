namespace Zamzam.Seeding.Models;

public class CategoryModel
{
    public int Id { get; set; }
    public string CategoryName { get; set; } = string.Empty;
    public string FilterType { get; set; }
    public Guid EntityId { get; set; }

}
