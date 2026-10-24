using Microsoft.EntityFrameworkCore.Storage;
using System.Data;
using Zamzam.Domain.V1.Common;

namespace Zamzam.Application.Interfaces.Repositories;

public interface IUnitOfWork
{
    IGenericRepository<T> Repository<T>() where T : BaseAuditableEntity;
    Task<int> Save(CancellationToken cancellationToken);
    Task<int> SaveAndRemoveCache(CancellationToken cancellationToken, params string[] cacheKeys);
    void RecreateCleanDatabase();
    Task RollBack();
    Task<IDbTransaction> BeginTransactionAsync(IsolationLevel isolationLevel);
    Task CommitTransactionAsync();
    IExecutionStrategy CreateStrategy();
    void Dispose();
}
