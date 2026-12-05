using Dream.Domain.V1.Entites;

namespace Dream.Application.Interfaces.Repositories;

public interface ISaleOrderRepository : IGenericRepository<SaleOrder>
{
    Task<SaleOrder> GetByNameAsync(string name);
}
