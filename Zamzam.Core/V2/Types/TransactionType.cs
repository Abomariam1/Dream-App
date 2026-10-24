namespace Zamzam.Domain.V2.Types;
/// <summary>
/// Specifies the type of financial operation to be performed.
/// </summary>
/// <remarks>Use this enumeration to indicate whether an operation is a credit, a debit, or unspecified. This is
/// commonly used in transaction processing or accounting scenarios to distinguish between adding to and subtracting
/// from an account balance.</remarks>
public enum TransactionType : byte
{
    Unspecified = 0,
    Credit,
    Debit
}