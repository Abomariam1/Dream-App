using ZamzamUiCompact.Models.Common;

namespace ZamzamUiCompact.Models;

public class ProductModel : Model
{
    public Guid ProductId { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public Guid CategoryId { get; set; }
    public decimal PurchasingPrice { get; set; }
    public decimal SellingCashPrice { get; set; }
    public decimal InstallmentPrice { get; set; }
    public decimal InstallmentValue { get; set; }
    public int Balance { get; set; }
    public CategoryModel Category { get; set; } = new CategoryModel();
    public Guid CreatedBy { get; set; } = Guid.Empty;
    public DateTime CreatedOn { get; set; } = DateTime.Now;
    public Guid UpdatedBy { get; set; } = Guid.Empty;
    public DateTime UpdatedOn { get; set; } = DateTime.Now;

    public override bool Equals(object? obj)
    {
        if(obj == null) return false;
        if(ReferenceEquals(this, obj)) return true;
        if(obj is not ProductModel other) return false;
        if(ReferenceEquals(this, other)) return true;

        return ProductId == other.ProductId
            && ProductName == other.ProductName;
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(ProductId, ProductName, PurchasingPrice, SellingCashPrice, InstallmentPrice, Balance);
    }
}
