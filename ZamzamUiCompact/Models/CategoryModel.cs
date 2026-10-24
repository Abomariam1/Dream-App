using ZamzamUiCompact.Models.FilterCandle;

namespace ZamzamUiCompact.Models;
public class CategoryModel: Model
{
    public int CategoryId { get; set; }
    public string CategoryName { get; set; } = string.Empty;
    public FilterType FilterType { get; set; }

}

