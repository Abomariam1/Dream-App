using Dream.Domain.V1.Common.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace Dream.Application.Interfaces.Repositories;

public interface IGenericRepository<T> where T : class, IAuditableEntity
{
    IQueryable<T> Entities { get; }
    public DbSet<T> Context { get; }

    #region Async methods
    Task<List<T>> GetAllAsync();
    Task<T> GetByIdAsync(Guid id);
    Task<T> GetByNameAsync(Expression<Func<T, bool>> criteria);
    Task<List<T>> GetListByCriteriaAsync(Expression<Func<T, bool>> criteria);
    Task<T> AddAsync(T entity);
    Task<T> UpdateAsync(T entity);
    Task<int> UpdateRangAsync(T[] entity);
    Task<T> SoftDeleteAsync(Guid id);
    Task<T> HardDeleteAsync(Guid id);
    Task AddRangAsync(List<T> values);
    #endregion

    #region Sync methods
    T Add(T entity);
    T? Update(T entity);
    T? SoftDelete(Guid id);
    T? HardDelete(Guid id);
    void AddRang(List<T> values);
    int UpdateRang(T[] entity);
    List<T> GetAll();
    List<T>? GetListByCriteria(Expression<Func<T, bool>> criteria);
    T? GetById(Guid id);
    T? GetByName(Expression<Func<T, bool>> criteria);
    T? HardDelete(T entity);
    #endregion

}
