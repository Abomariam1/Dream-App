namespace Zamzam.Domain.V2.Types;

/// <summary>
/// Specifies the available types of invoices.
/// </summary>
/// <remarks>Use this enumeration to indicate whether an invoice is paid in full at the time of purchase or
/// through installment payments. The value determines how payment terms and processing are handled in related
/// operations.</remarks>
public enum InvoiceType
{
    Cash,
    Installment,
}
