using Dream.Domain.V1.Entites;

namespace Dream.Application.DTOs.V1.Lite;

public class ProductLiteDto
{
    public Guid ProductId { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public decimal InstallmentValue { get; set; }

    public static explicit operator ProductLiteDto(Product v) =>
        v is null ? new ProductLiteDto()
        :
        new ProductLiteDto()
        {
            ProductId = v.Id,
            ProductName = v.Name,
            InstallmentValue = v.InstallmentValue
        };
}
