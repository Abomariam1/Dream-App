using ZamzamUiCompact.Models.Common;

namespace ZamzamUiCompact.Models;

public class PurchasesInvSuppModel : Model
{
    public Guid PurchaseId { get; set; }
    public int SuppInvID { get; set; }
}
