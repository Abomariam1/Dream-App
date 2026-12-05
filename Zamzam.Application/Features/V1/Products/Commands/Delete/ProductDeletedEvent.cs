using Dream.Domain.V1.Common;
using Dream.Domain.V1.Entites;

namespace Dream.Application.Features.V1.Products.Commands.Delete;

public class ProductDeletedEvent(Product product) : BaseEvent
{
    public Product Product => product;
}
