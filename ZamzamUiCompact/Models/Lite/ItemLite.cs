namespace ZamzamUiCompact.Models.Lite;

public class ItemLite : Model
{
    public int ItemId { get; set; }
    public string ItemName { get; set; } = string.Empty;
    public decimal InstallmentValue { get; set; }
}
