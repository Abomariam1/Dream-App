namespace Zamzam.Seeding.Models;
public sealed class SellMap: ClassMap<SalesModelSeading>
{
    public SellMap()
    {
        Map(m => m.CustomerName);
        Map(m => m.Phone);
        Map(m => m.Address);
        Map(m => m.NationalId)
            .TypeConverterOption.NumberStyles(NumberStyles.AllowExponent);
        Map(m => m.Village);
        Map(m => m.City);
        Map(m => m.Amount);
        Map(m => m.SellDate);
        Map(m => m.Payed);
        Map(m => m.Remaining);
        Map(M => M.Notes);
        Map(m => m.Sellers);
        Map(m => m.ItemName);
        Map(m => m.InvoiceType);
        Map(m => m.SellsLeader);
    }

}

