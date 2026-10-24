namespace Zamzam.Application.Features.V1.InstallmentPayment.Queries;
public class DelayedItemsDetalis
{
    public string ItemName { get; set; } = string.Empty;
    public int Quantity { get; set; }
    public int Payed { get; set; }
    public int Price { get; set; }
    public int InstallmentItemValue { get; set; }
    public int Remain { get; set; }
    public string Saler { get; set; } = string.Empty;

}
