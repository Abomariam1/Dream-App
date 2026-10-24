using Zamzam.Domain.V2.Entites;

namespace Zamzam.Domain.V2.Types;

/// <summary>
/// Specifies the possible states of an order in the order processing workflow.
/// </summary>
/// <remarks>Use this enumeration to represent and track the current status of an order as it progresses through
/// its lifecycle, such as draft creation, confirmation, completion, cancellation, or return. The values are intended to
/// support business logic that depends on the order's state.</remarks>
public enum OrderStatus
{
    Draft,
    Confirmed,
    Completed,
    Cancelled,
    Returned
}
