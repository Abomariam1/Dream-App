namespace Zamzam.Seeding.Models;

public class ProductModel
{
    public int Id { get; set; }
    public string Name { get; set; }
    public decimal PurchasingPrice { get; set; }
    public decimal SellingCashPrice { get; set; }
    public decimal InstallmentPrice { get; set; }
    public decimal InstallmentValue { get; set; }
    public int Balance { get; set; }
    public int ProductCategoryId { get; set; }
    public Guid ItemCategoryGuid { get; set; }
    public Guid EntityId { get; set; }
}
