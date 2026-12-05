using Dream.Domain.V1.Entites;
using Dream.Domain.V1.Types;

namespace Dream.Application.DTOs.V1;

public class ProductCategoryDto
{
    public Guid CategoryId { get; set; }
    public string CategoryName { get; set; } = string.Empty;
    public FilterType FilterType { get; set; }

    public static explicit operator ProductCategoryDto(ProductCategory v) => v != null ? new ProductCategoryDto
    {
        CategoryId = v.Id,
        CategoryName = v.CategoryName,
        FilterType = v.FilterType,
    } :
        new ProductCategoryDto();
}

