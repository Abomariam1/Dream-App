namespace ZamzamUiCompact.Models.Queries;
public class ReturnSalesQueryModel: Model
{
    public int CustomerId { get; set; }
    public string CustomerName { get; set; } = string.Empty;
    public int VillageId { get; set; }
    public string VillageName { get; set; } = string.Empty;
    public DateTime ReturnDate { get; set; }
    public string ResoneForReturn { get; set; } = string.Empty;
    public int EmployeeId { get; set; }
    public string EmployeeName { get; set; } = string.Empty;
    public int ItemId { get; set; }
    public string ItemName { get; set; } = string.Empty;

}
