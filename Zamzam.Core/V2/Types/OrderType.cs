namespace Zamzam.Domain.V2.Types;
/// <summary>
/// Specifies the type of order for business transactions.
/// </summary>
/// <remarks>Use this enumeration to indicate whether an order is a purchase, sale, return, or maintenance
/// transaction. The value determines how the order is processed and reported within the system.</remarks>
public enum OrderType : byte
{
    Purchase,
    Sale,
    PurchaseReturn,
    SaleReturn,
    Maintenance
}
