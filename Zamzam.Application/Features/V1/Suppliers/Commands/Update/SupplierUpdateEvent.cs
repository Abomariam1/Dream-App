using Dream.Domain.V1.Common;
using Dream.Domain.V1.Entites;

namespace Dream.Application.Features.V1.Suppliers.Commands.Update;

public class SupplierUpdateEvent(Supplier supplier): BaseEvent
{
    public Supplier Supplier { get; } = supplier;
}
