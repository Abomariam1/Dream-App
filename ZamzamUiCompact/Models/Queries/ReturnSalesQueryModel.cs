using ZamzamUiCompact.Models.Common;

namespace ZamzamUiCompact.Models.Queries;

public class ReturnSalesQueryModel : Model
{
    public Guid CustomerId { get; set; }
    public string CustomerName { get; set; } = string.Empty;
    public Guid VillageId { get; set; }
    public string VillageName { get; set; } = string.Empty;
    public DateTime ReturnDate { get; set; }
    public string ResoneForReturn { get; set; } = string.Empty;
    public Guid RecipientId { get; set; }
    public string RecipientName { get; set; } = string.Empty;
    public Guid ProductId { get; set; }
    public string ProductName { get; set; } = string.Empty;

}
