using Zamzam.Domain.V1.Entites;

namespace Zamzam.Application.DTOs.V1;

public class ItemDTO : DtoBase
{
    public Guid EntityId { get; set; }
    public int ItemId { get; set; }
    public string ItemName { get; set; } = string.Empty;
    public int CategoryId { get; set; }
    public decimal PurchasingPrice { get; set; }
    public decimal SellingCashPrice { get; set; }
    public decimal InstallmentPrice { get; set; }
    public decimal InstallmentValue { get; set; }
    public int Balance { get; set; }
    public ItemCategoryDto? Category { get; set; }

    public static explicit operator ItemDTO(Item v) => new()
    {
        EntityId = v.EntityId,
        ItemId = v.Id,
        ItemName = v.Name,
        CategoryId = v.ItemCategoryId,
        PurchasingPrice = v.PurchasingPrice,
        SellingCashPrice = v.SellingCashPrice,
        InstallmentPrice = v.InstallmentPrice,
        InstallmentValue = v.InstallmentValue,
        Balance = v.Balance,
        Category = (ItemCategoryDto)(v.ItemCategory ?? new()),
        CreatedBy = v.CreatedBy,
        CreatedDate = v.CreatedDate,
        UpdatedBy = v.UpdatedBy,
        UpdatedDate = v.UpdatedDate,
    };
}
