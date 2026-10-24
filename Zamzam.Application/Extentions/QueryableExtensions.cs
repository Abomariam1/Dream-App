using Zamzam.Shared;

namespace Zamzam.Application.Extentions;

public static class QueryableExtensions
{
    public static async Task<PaginatedResult<T>> ToPaginatedListAsync<T>(
        this IQueryable<T> source,
        int pageNumber = 1,
        int pageSize = 10,
        CancellationToken cancellationToken = default) where T : class
    {
        pageNumber = pageNumber <= 0 ? 1 : pageNumber;
        pageSize = pageSize == 0 ? 10 : pageSize;
        int count = source.Count();
        List<T> itmes = [.. source.Skip((pageNumber - 1) * pageSize).Take(pageSize)];
        return await Task.FromResult(PaginatedResult<T>.Create(itmes, count, pageNumber, pageSize)).ConfigureAwait(false);
    }
}
