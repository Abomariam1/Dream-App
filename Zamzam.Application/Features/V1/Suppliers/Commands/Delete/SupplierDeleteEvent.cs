using Dream.Domain.V1.Common;
using Dream.Domain.V1.Entites;

namespace Dream.Application.Features.V1.Suppliers.Commands.Delete;

public class SupplierDeleteEvent(Supplier supplier) : BaseEvent
{
    public Supplier Supplier => supplier;
}
