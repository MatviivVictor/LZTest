namespace LZTest.Application.Extensions;

public static class QueryableExtensions
{
    public static IQueryable<T> ApplyPagination<T>(this IQueryable<T> query, int page, int pageSize) => query.Skip((page - 1) * pageSize).Take(pageSize);
    
}