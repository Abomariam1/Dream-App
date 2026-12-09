using ZamzamUiCompact.Models.Common;

namespace ZamzamUiCompact.Models.DashBoard;

public class Top10ProductsModel : Model
{
    public string ProductName { get; set; } = string.Empty;
    public int QuantitySold { get; set; }
    public int Rank { get; set; }
}
