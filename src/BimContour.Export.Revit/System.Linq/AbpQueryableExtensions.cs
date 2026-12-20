using System.Linq.Dynamic.Core;
using System.Linq.Expressions;
using Volo.Abp;

namespace System.Linq;

internal static class AbpQueryableExtensions
{
	public static IQueryable<T> PageBy<T>(this IQueryable<T> query, int skipCount, int maxResultCount)
	{
		Check.NotNull(query, "query");
		return query.Skip(skipCount).Take(maxResultCount);
	}

	public static TQueryable PageBy<T, TQueryable>(this TQueryable query, int skipCount, int maxResultCount) where TQueryable : IQueryable<T>
	{
		Check.NotNull(query, "query");
		return (TQueryable)query.Skip(skipCount).Take(maxResultCount);
	}

	public static IQueryable<T> WhereIf<T>(this IQueryable<T> query, bool condition, Expression<Func<T, bool>> predicate)
	{
		Check.NotNull(query, "query");
		if (!condition)
		{
			return query;
		}
		return query.Where(predicate);
	}

	public static TQueryable WhereIf<T, TQueryable>(this TQueryable query, bool condition, Expression<Func<T, bool>> predicate) where TQueryable : IQueryable<T>
	{
		Check.NotNull(query, "query");
		if (!condition)
		{
			return query;
		}
		return (TQueryable)query.Where(predicate);
	}

	public static IQueryable<T> WhereIf<T>(this IQueryable<T> query, bool condition, Expression<Func<T, int, bool>> predicate)
	{
		Check.NotNull(query, "query");
		if (!condition)
		{
			return query;
		}
		return query.Where(predicate);
	}

	public static TQueryable WhereIf<T, TQueryable>(this TQueryable query, bool condition, Expression<Func<T, int, bool>> predicate) where TQueryable : IQueryable<T>
	{
		Check.NotNull(query, "query");
		if (!condition)
		{
			return query;
		}
		return (TQueryable)query.Where(predicate);
	}

	public static TQueryable OrderByIf<T, TQueryable>(this TQueryable query, bool condition, string sorting) where TQueryable : IQueryable<T>
	{
		Check.NotNull(query, "query");
		if (!condition)
		{
			return query;
		}
		return (TQueryable)query.OrderBy(sorting);
	}
}
