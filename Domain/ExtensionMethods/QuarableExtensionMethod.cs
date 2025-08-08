namespace Domain.ExtensionMethods;

public static class QuarableExtensionMethod
{
    public static IQueryable<T> PageBy<T>([NotNull] this IQueryable<T> query, int pageIndex, int maxResultCount)
    {
        int count = (pageIndex - 1) * maxResultCount;
        return query.Skip(count).Take(maxResultCount);
    }

    public static TQueryable PageBy<T, TQueryable>([NotNull] this TQueryable query, int pageIndex, int maxResultCount) where TQueryable : IQueryable<T>
    {
        return (TQueryable)query.Skip(pageIndex - 1).Take(maxResultCount);
    }
}
