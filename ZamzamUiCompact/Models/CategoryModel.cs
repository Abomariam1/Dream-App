using ZamzamUiCompact.Models.Common;
using ZamzamUiCompact.Models.FilterCandle;

namespace ZamzamUiCompact.Models;

public class CategoryModel : Model
{
    public Guid CategoryId { get; set; }
    public string CategoryName { get; set; } = string.Empty;
    public FilterType FilterType { get; set; }

}

