namespace ZamzamUiCompact.Models.Pivots;

public class CollectorAddedAndFinshedItemsModel : Model
{
    public string EmployeeName { get; set; } = string.Empty;
    public int? EmployeeId { get; set; }
    public int AddedItemsCount { get; set; }
    public decimal AddedItemsInstallmentValue { get; set; }
    public decimal FinishedItemsInstallmentValue { get; set; }

}
