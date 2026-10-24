using Zamzam.Domain.V1.Entites;

namespace Zamzam.Application.DTOs.V1.Lite;

public class ProductLiteDto
{
    public int ItemId { get; set; }
    public string ItemName { get; set; } = string.Empty;
    public decimal InstallmentValue { get; set; }

    public static explicit operator ProductLiteDto(Item v) =>
        v is null ? new ProductLiteDto()
        :
        new ProductLiteDto()
        {
            ItemId = v.Id,
            ItemName = v.Name,
            InstallmentValue = v.InstallmentValue
        };
}
