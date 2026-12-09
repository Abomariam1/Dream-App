using ZamzamUiCompact.Models.Common;

namespace ZamzamUiCompact.Models.Queries;

public class SalesRepresintativesOrdersQueryModel : Model
{
    public string CustomerName { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
    public int ProductCount { get; set; }
    public string ProductNames { get; set; } = string.Empty;
    public string VillageName { get; set; } = string.Empty;
    public DateTime SalesDate { get; set; }
    public string InvoiceType { get; set; } = string.Empty; // نوع الفاتورة {كاش,اجل} و
    public decimal Total { get; set; }
    public decimal Payed { get; set; }
    public decimal Remainnig { get; set; }
    public string EmployeeName { get; set; } = string.Empty;
}

