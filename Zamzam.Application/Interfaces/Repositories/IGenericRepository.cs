using System.Linq.Expressions;
using Zamzam.Domain.V1.Common.Interfaces;

namespace Zamzam.Application.Interfaces.Repositories;

public interface IGenericRepository<T> where T : class, IAuditableEntity
{
    IQueryable<T> Entities { get; }

    #region Async methods
    Task<List<T>> GetAllAsync();
    Task<T> GetByIdAsync(int id);
    Task<T> GetByNameAsync(Expression<Func<T, bool>> criteria);
    Task<List<T>> GetListByCriteriaAsync(Expression<Func<T, bool>> criteria);
    Task<T> AddAsync(T entity);
    Task<T> UpdateAsync(T entity);
    Task<int> UpdateRangAsync(T[] entity);
    Task<T> SoftDeleteAsync(int id);
    Task<T> HardDeleteAsync(int id);
    Task AddRangAsync(List<T> values);
    #endregion

    #region Sync methods
    T Add(T entity);
    T? Update(T entity);
    T? SoftDelete(int id);
    T? HardDelete(int id);
    void AddRang(List<T> values);
    int UpdateRang(T[] entity);
    List<T> GetAll();
    List<T>? GetListByCriteria(Expression<Func<T, bool>> criteria);
    T? GetById(int id);
    T? GetByName(Expression<Func<T, bool>> criteria);
    T? HardDelete(T entity);
    #endregion

}
