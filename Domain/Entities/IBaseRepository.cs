namespace Domain.Entities;

public interface IBaseRepository<T> where T : class
{
    Task<IEnumerable<T>> GetAllAsync(
        Expression<Func<T, bool>>? filter = null,
        string? includeProperties = null,
        bool ignoreQueryFilters = false,
        int? skip = null,
        int? take = null,
        Func<IQueryable<T>, IOrderedQueryable<T>>? orderBy = null);

    Task<bool> CreateAsync(T entity);
    Task<T> GetFirstOrDefaultAsync(
        Expression<Func<T, bool>> filter,
        string? includeProperties = null);

    Task<T> GetFirstOrDefaultWithoutTrackingAsync(
        Expression<Func<T, bool>> filter,
        string? includeProperties = null);

    bool Update(T entity);
    bool Delete(T entity);
    Task<bool> IsExistAsync(Guid id);
    Task<int> CountAsync(Expression<Func<T, bool>>? filter);

    Task SaveAsync();
}
