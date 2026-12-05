namespace Dream.Application.DTOs.V1.Installments;

public class CollectorAddedAndFinshedItemsDto
{
    public string EmployeeName { get; set; } = string.Empty;
    public Guid? EmployeeId { get; set; }
    public int AddedProductsCount { get; set; }
    public decimal AddedProductsInstallmentValue { get; set; }
    public decimal FinishedProductsInstallmentValue { get; set; }

}
