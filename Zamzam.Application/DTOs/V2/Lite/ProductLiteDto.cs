using Zamzam.Domain.V2.Entites;

namespace Zamzam.Application.DTOs.V2.Lite;

public class ProductLiteDto
{
    public Guid ProductId { get; set; }
    public string roductName { get; set; } = string.Empty;

    public static explicit operator ProductLiteDto(Product v) =>
        v is null ? new ProductLiteDto()
        :
        new ProductLiteDto()
        {
            ProductId = v.Id,
            roductName = v.Name,
        };
}
