using Zamzam.Domain.V1.Entites;
using Zamzam.Domain.V1.Types;

namespace Zamzam.Application.DTOs.V1;
public class ItemCategoryDto
{
    public int CategoryId { get; set; }
    public string CategoryName { get; set; } = string.Empty;
    public FilterType FilterType { get; set; }

    public static explicit operator ItemCategoryDto(ItemCategory v) => v != null ? new ItemCategoryDto
    {
        CategoryId = v.Id,
        CategoryName = v.CategoryName,
        FilterType = v.FilterType,
    } :
        new ItemCategoryDto();
}

