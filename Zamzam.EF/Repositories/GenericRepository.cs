using Dream.Application.Interfaces.Repositories;
using Dream.Domain.V1.Common;
using Dream.EF.Context;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using System.Linq.Expressions;

namespace Dream.EF.Repositories;

public class GenericRepository<T>(ApplicationDbContext dbContext) : IGenericRepository<T> where T : BaseAuditableEntity, new()
{
    public IQueryable<T> Entities => dbContext.Set<T>();
    public DbSet<T> Context => dbContext.Set<T>();
    public async Task<T> AddAsync(T entity)
    {
        EntityEntry<T>? result = await dbContext.Set<T>().AddAsync(entity);
        var context = dbContext.Set<T>();
        return result.Entity;
    }

    public async Task<T> UpdateAsync(T entity)
    {
        T? updated = await dbContext.Set<T>().FindAsync(entity.Id) is not null
            ? dbContext.Set<T>().Update(entity).Entity
            : throw new ArgumentException("Entity not found", nameof(entity));

        return updated;
    }

    public async Task<T> SoftDeleteAsync(Guid id)
    {
        T? exist = await dbContext.Set<T>().FindAsync(id) ?? throw new NullReferenceException("The entity not found");
        exist.IsDeleted = true;
        EntityEntry<T>? updated = dbContext.Set<T>().Update(exist);
        return updated.Entity;
    }

    public async Task<T> HardDeleteAsync(Guid id)
    {
        T? exist = await dbContext.Set<T>().FindAsync(id) ?? throw new NullReferenceException("The entity not found");
        EntityEntry<T>? deleted = dbContext.Set<T>().Remove(exist);
        return deleted.Entity;

    }

    public T HardDelete(T entity)
    {
        return dbContext.Set<T>().Remove(entity).Entity;
    }

    public async Task<int> UpdateRangAsync(T[] entities)
    {
        var result = await dbContext.Set<T>()
              .ExecuteUpdateAsync<T>(x =>
              x.SetProperty(x => x.Id, x => x.Id));
        return result;
    }

    public async Task<List<T>> GetAllAsync() => await Entities.ToListAsync();

    public async Task<T>? GetByIdAsync(Guid id) => await Entities.FirstOrDefaultAsync(x => x.Id == id);

    public async Task<T> GetByNameAsync(Expression<Func<T, bool>> criteria)
    {
        T? entity = await Entities.SingleOrDefaultAsync(criteria);
        if(entity is null)
            return new T();
        return entity;
    }

    public async Task<List<T>> GetListByCriteriaAsync(Expression<Func<T, bool>> criteria)
    {
        IQueryable<T>? entities = Entities.Where(criteria);
        if(entities is null)
            return [];
        return await entities.ToListAsync();
    }

    public async Task AddRangAsync(List<T> values)
    {
        await dbContext.Set<T>().AddRangeAsync(values);
    }

    #region SyncMetods
    public T Add(T entity)
    {
        EntityEntry<T>? result = dbContext.Set<T>().Add(entity);
        return result.Entity;
    }

    public T Update(T entity)
    {
        T? updated = dbContext.Set<T>().Find(entity.Id) is not null
            ? dbContext.Set<T>().Update(entity).Entity
            : throw new ArgumentException("Entity not found", nameof(entity));

        return updated;
    }

    public T SoftDelete(Guid id)
    {
        T? exist = dbContext.Set<T>().Find(id) ?? throw new NullReferenceException($"The entity {nameof(T)} not found");
        exist.IsDeleted = true;
        EntityEntry<T>? updated = dbContext.Set<T>().Update(exist);
        return updated.Entity;
    }

    public T? HardDelete(Guid id)
    {
        T? exist = dbContext.Set<T>().Find(id) ?? throw new NullReferenceException("The entity not found");
        EntityEntry<T>? deleted = dbContext.Set<T>().Remove(exist);
        return deleted.Entity;
    }

    public void AddRang(List<T> values) => dbContext.Set<T>().AddRange(values);

    public int UpdateRang(T[] entity)
    {
        var result = dbContext.Set<T>()
      .ExecuteUpdate<T>(x =>
      x.SetProperty(x => x.Id, x => x.Id));
        return result;
    }

    public List<T> GetAll() => [.. Entities];

    public List<T> GetListByCriteria(Expression<Func<T, bool>> criteria)
    {
        IQueryable<T>? entities = Entities.Where(criteria);
        if(entities is null)
            return [];
        return [.. entities];

    }

    public T? GetById(Guid id) => Entities.SingleOrDefault(x => x.Id == id);

    public T? GetByName(Expression<Func<T, bool>> criteria)
    {
        T? entity = Entities.SingleOrDefault(criteria);
        if(entity is null)
            return new T();
        return entity;
    }

}
#endregion
