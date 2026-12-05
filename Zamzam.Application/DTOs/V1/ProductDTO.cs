using Dream.Domain.V1.Entites;

namespace Dream.Application.DTOs.V1;

public class ProductDTO : DtoBase
{
    public Guid ProductId { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public Guid CategoryId { get; set; }
    public decimal PurchasingPrice { get; set; }
    public decimal SellingCashPrice { get; set; }
    public decimal InstallmentPrice { get; set; }
    public decimal InstallmentValue { get; set; }
    public int Balance { get; set; }
    public ProductCategoryDto? Category { get; set; }

    public static explicit operator ProductDTO(Product v) => new()
    {
        ProductId = v.Id,
        ProductName = v.Name,
        CategoryId = v.ProductCategoryId,
        PurchasingPrice = v.PurchasingPrice,
        SellingCashPrice = v.SellingCashPrice,
        InstallmentPrice = v.InstallmentPrice,
        InstallmentValue = v.InstallmentValue,
        Balance = v.Balance,
        Category = (ProductCategoryDto)(v.ProductCategory ?? new()),
        CreatedBy = v.CreatedBy,
        CreatedDate = v.CreatedDate,
        UpdatedBy = v.UpdatedBy,
        UpdatedDate = v.UpdatedDate,
    };
}
