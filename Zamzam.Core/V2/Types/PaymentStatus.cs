using Zamzam.Domain.V2.Entites;

namespace Zamzam.Domain.V2.Types;

/// <summary>
/// Specifies the status of a payment in a transaction lifecycle.
/// </summary>
/// <remarks>Use this enumeration to represent whether a payment is unpaid, partially paid, fully paid, or
/// overpaid. This can be useful for tracking and processing payment states in billing or invoicing systems.</remarks>
public enum PaymentStatus
{
    Unpaid,
    Partial,
    Paid,
    Overpaid
}
