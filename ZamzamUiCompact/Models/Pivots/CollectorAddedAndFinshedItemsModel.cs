using ZamzamUiCompact.Models.Common;

namespace ZamzamUiCompact.Models.Pivots;

public class CollectorAddedAndFinshedItemsModel : Model
{
    public string EmployeeName { get; set; } = string.Empty;
    public Guid? EmployeeId { get; set; }
    public int AddedProductsCount { get; set; }
    public decimal AddedProductsInstallmentValue { get; set; }
    public decimal FinishedProductsInstallmentValue { get; set; }

}
