namespace Infrastructure.Repositories;

public class BaseRepository<T>(EmployeeDBContext context) : IBaseRepository<T> where T : class
{
    protected EmployeeDBContext _context = context;
    internal DbSet<T> dbSet = context.Set<T>();
    private static readonly char[] separator = [','];

    public async Task<IEnumerable<T>> GetAllAsync(Expression<Func<T, bool>>? filter = null,
        string? includeProperties = null,
        bool ignoreQueryFilters = false,
        int? skip = null, int? take = null, 
        Func<IQueryable<T>, IOrderedQueryable<T>>? orderBy = null)
    {
        IQueryable<T> query = includeProperties is null ? dbSet.AsNoTracking() : dbSet;

        query = includeProperties is not null ? BaseRepository<T>.GetIncludedData(includeProperties, separator, query) : query;

        if (filter is not null)
            query = query.Where(filter);

        if (ignoreQueryFilters)
            query = query.IgnoreQueryFilters();

        if (orderBy is not null)
            return await orderBy(query).ToListAsync();

        if (skip.HasValue)
            query = query.Skip(skip.Value);

        if (take.HasValue)
            query = query.Take(take.Value);

        return await query.ToListAsync();
    }
    public async Task<bool> CreateAsync(T entity)
    {
        await dbSet.AddAsync(entity);
        return true;
    }

    public async Task<T> GetFirstOrDefaultAsync(Expression<Func<T, bool>> filter, string? includeProperties = null)
    {
        IQueryable<T> query = includeProperties is null ? dbSet.AsNoTracking() : dbSet;

        query = includeProperties is not null ? GetIncludedData(includeProperties, separator, query, false) : query;

        if (filter is not null)
            query = query.Where(filter);

        return (await query.FirstOrDefaultAsync())!;
    }

    public async Task<T> GetFirstOrDefaultWithoutTrackingAsync(Expression<Func<T, bool>> filter, string? includeProperties = null)
    {
        IQueryable<T> query = dbSet;

        query = includeProperties is not null ? GetIncludedData(includeProperties, separator, query, true) : query;

        if (filter is not null)
            query = query.Where(filter);

        return (await query.FirstOrDefaultAsync())!;
    }

    public bool Update(T entity)
    {
        dbSet.Update(entity);
        return true;
    }

    public bool Delete(T entity)
    {
        dbSet.Remove(entity);
        return true;
    }

    public async Task<int> CountAsync(Expression<Func<T, bool>>? filter)
    {
        IQueryable<T> query = dbSet.AsNoTracking();

        if (filter is not null)
            query = query.Where(filter);

        return await query.CountAsync();
    }

    public async Task<bool> IsExistAsync(Guid id) =>
        await dbSet.FindAsync(id) is not null;

    public async Task SaveAsync() =>
        await _context.SaveChangesAsync();

    private static IQueryable<T> GetIncludedData(string? includeProperties, char[] separator, IQueryable<T> query, bool isTracked = true)
    {

        includeProperties?
            .Split(separator, StringSplitOptions.RemoveEmptyEntries)
            .ToList()
            .ForEach(includeProperty => query = isTracked ? query.Include(includeProperty).AsSplitQuery() : query.Include(includeProperty).AsSplitQuery().AsNoTracking());

        return query;
    }
}
