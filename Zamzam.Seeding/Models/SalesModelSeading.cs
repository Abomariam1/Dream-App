namespace Zamzam.Seeding.Models;
public class SalesModelSeading
{
    public string CustomerName { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
    public long NationalId { get; set; }
    public string Village { get; set; } = string.Empty;
    public string City { get; set; } = string.Empty;
    public string Notes { get; set; } = string.Empty;
    public int Amount { get; set; }
    public DateTime SellDate { get; set; }
    public decimal Payed { get; set; }
    public decimal Remaining { get; set; }
    public decimal Total => Amount * (Payed + Remaining);
    public string Sellers { get; set; } = string.Empty;
    public string ItemName { get; set; } = string.Empty;
    public string InvoiceType { get; set; } = string.Empty;
    public string SellsLeader { get; set; } = string.Empty;

    public override string ToString()
    {
        return $"CustomerName:{CustomerName} == Phone:{Phone} == Address:{Address} {Environment.NewLine} " +
            $" NationalId:{NationalId} == Village:{Village} == City:{City} == Notes:{Notes} {Environment.NewLine}" +
            $"Invoce Details => {Environment.NewLine}" +
            $"Date:{SellDate} - Amount:{Amount} Price:{Total} - Payed:{Payed} - Remaining:{Remaining} - Invoive Type:{InvoiceType}{Environment.NewLine}" +
            $"Sellers{Sellers} - Sells Leader:{SellsLeader} {Environment.NewLine}" +
            $"===============================================================================";
    }


}

