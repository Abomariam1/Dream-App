using Zamzam.Domain.V1.Common;
using Zamzam.Domain.V1.Entites;

namespace Zamzam.Application.Features.V1.Suppliers.Commands.Update;

public class SupplierUpdateEvent(Supplier supplier): BaseEvent
{
    public Supplier Supplier { get; } = supplier;
}
