using ZamzamUiCompact.Models.Common;

namespace ZamzamUiCompact.Models.Lite;

public class ProductLite : Model
{
    public Guid ProductId { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public decimal InstallmentValue { get; set; }
}
