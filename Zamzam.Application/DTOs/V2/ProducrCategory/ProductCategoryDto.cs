using Zamzam.Domain.V2.Entites;
using Zamzam.Domain.V2.Types;

namespace Zamzam.Application.DTOs.V2.ProducrCategory;

public class ProductCategoryDto : DtoBase
{
    public Guid CategoryId { get; set; }
    public string CategoryName { get; set; } = string.Empty;
    public FilterType FilterType { get; set; }

    public static explicit operator ProductCategoryDto(ProductCategory v) => v == null ? new() : new ProductCategoryDto
    {
        CategoryId = v.Id,
        CategoryName = v.CategoryName,
        FilterType = v.FilterType,
        CreatedBy = v.CreatedBy,
        CreatedDate = v.CreatedDate,
        UpdatedBy = v.UpdatedBy,
        UpdatedDate = v.UpdatedDate
    };

}
