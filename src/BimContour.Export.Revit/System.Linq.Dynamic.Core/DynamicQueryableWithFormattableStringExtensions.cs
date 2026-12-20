using System.Collections;
using System.Text.RegularExpressions;

namespace System.Linq.Dynamic.Core;

internal static class DynamicQueryableWithFormattableStringExtensions
{
	private static readonly Regex ReplaceArgumentsRegex = new Regex("{(\\d+)}", RegexOptions.Compiled);

	public static IQueryable WhereInterpolated(this IQueryable source, ParsingConfig config, FormattableString predicate)
	{
		string predicate2 = ParseFormattableString(predicate, out object[] args);
		return source.Where(config, predicate2, args);
	}

	public static IQueryable WhereInterpolated(this IQueryable source, FormattableString predicate)
	{
		string predicate2 = ParseFormattableString(predicate, out object[] args);
		return source.Where(predicate2, args);
	}

	public static IQueryable<TSource> WhereInterpolated<TSource>(this IQueryable<TSource> source, ParsingConfig config, FormattableString predicate)
	{
		string predicate2 = ParseFormattableString(predicate, out object[] args);
		return source.Where(config, predicate2, args);
	}

	public static IQueryable<TSource> WhereInterpolated<TSource>(this IQueryable<TSource> source, FormattableString predicate)
	{
		string predicate2 = ParseFormattableString(predicate, out object[] args);
		return source.Where(predicate2, args);
	}

	public static bool AllInterpolated(this IQueryable source, FormattableString predicate)
	{
		string predicate2 = ParseFormattableString(predicate, out object[] args);
		return source.All(predicate2, args);
	}

	public static bool AllInterpolated(this IQueryable source, ParsingConfig config, FormattableString predicate)
	{
		string predicate2 = ParseFormattableString(predicate, out object[] args);
		return source.All(config, predicate2, args);
	}

	public static bool AnyInterpolated(this IQueryable source, ParsingConfig config, FormattableString predicate)
	{
		string predicate2 = ParseFormattableString(predicate, out object[] args);
		return source.Any(config, predicate2, args);
	}

	public static bool AnyInterpolated(this IQueryable source, FormattableString predicate)
	{
		string predicate2 = ParseFormattableString(predicate, out object[] args);
		return source.Any(predicate2, args);
	}

	public static double AverageInterpolated(this IQueryable source, ParsingConfig config, FormattableString predicate)
	{
		string predicate2 = ParseFormattableString(predicate, out object[] args);
		return source.Average(config, predicate2, args);
	}

	public static double AverageInterpolated(this IQueryable source, FormattableString predicate)
	{
		string predicate2 = ParseFormattableString(predicate, out object[] args);
		return source.Average(predicate2, args);
	}

	public static dynamic SingleInterpolated(this IQueryable source, ParsingConfig config, FormattableString predicate)
	{
		string predicate2 = ParseFormattableString(predicate, out object[] args);
		return source.Single(config, predicate2, args);
	}

	public static dynamic SingleInterpolated(this IQueryable source, FormattableString predicate)
	{
		string predicate2 = ParseFormattableString(predicate, out object[] args);
		return source.Single(predicate2, args);
	}

	public static dynamic SingleOrDefaultInterpolated(this IQueryable source, ParsingConfig config, FormattableString predicate)
	{
		string predicate2 = ParseFormattableString(predicate, out object[] args);
		return source.SingleOrDefault(config, predicate2, args);
	}

	public static dynamic SingleOrDefaultInterpolated(this IQueryable source, FormattableString predicate)
	{
		string predicate2 = ParseFormattableString(predicate, out object[] args);
		return source.SingleOrDefault(predicate2, args);
	}

	public static IQueryable SkipWhileInterpolated(this IQueryable source, ParsingConfig config, FormattableString predicate)
	{
		string predicate2 = ParseFormattableString(predicate, out object[] args);
		return source.SkipWhile(config, predicate2, args);
	}

	public static IQueryable SkipWhileInterpolated(this IQueryable source, FormattableString predicate)
	{
		string predicate2 = ParseFormattableString(predicate, out object[] args);
		return source.SkipWhile(predicate2, args);
	}

	public static IQueryable TakeWhileInterpolated(this IQueryable source, ParsingConfig config, FormattableString predicate)
	{
		string predicate2 = ParseFormattableString(predicate, out object[] args);
		return source.TakeWhile(config, predicate2, args);
	}

	public static IQueryable TakeWhileInterpolated(this IQueryable source, FormattableString predicate)
	{
		string predicate2 = ParseFormattableString(predicate, out object[] args);
		return source.TakeWhile(predicate2, args);
	}

	public static object SumInterpolated(this IQueryable source, ParsingConfig config, FormattableString predicate)
	{
		string predicate2 = ParseFormattableString(predicate, out object[] args);
		return source.Sum(config, predicate2, args);
	}

	public static object SumInterpolated(this IQueryable source, FormattableString predicate)
	{
		string predicate2 = ParseFormattableString(predicate, out object[] args);
		return source.Sum(predicate2, args);
	}

	public static int CountInterpolated(this IQueryable source, ParsingConfig config, FormattableString predicate)
	{
		string predicate2 = ParseFormattableString(predicate, out object[] args);
		return source.Count(config, predicate2, args);
	}

	public static int CountInterpolated(this IQueryable source, FormattableString predicate)
	{
		string predicate2 = ParseFormattableString(predicate, out object[] args);
		return source.Count(predicate2, args);
	}

	public static dynamic FirstInterpolated(this IQueryable source, ParsingConfig config, FormattableString predicate)
	{
		string predicate2 = ParseFormattableString(predicate, out object[] args);
		return source.First(config, predicate2, args);
	}

	public static dynamic FirstInterpolated(this IQueryable source, FormattableString predicate)
	{
		string predicate2 = ParseFormattableString(predicate, out object[] args);
		return source.First(predicate2, args);
	}

	public static dynamic FirstOrDefaultInterpolated(this IQueryable source, ParsingConfig config, FormattableString predicate)
	{
		string predicate2 = ParseFormattableString(predicate, out object[] args);
		return source.FirstOrDefault(config, predicate2, args);
	}

	public static dynamic FirstOrDefaultInterpolated(this IQueryable source, FormattableString predicate)
	{
		string predicate2 = ParseFormattableString(predicate, out object[] args);
		return source.FirstOrDefault(predicate2, args);
	}

	public static dynamic LastInterpolated(this IQueryable source, ParsingConfig config, FormattableString predicate)
	{
		string predicate2 = ParseFormattableString(predicate, out object[] args);
		return source.Last(config, predicate2, args);
	}

	public static dynamic LastInterpolated(this IQueryable source, FormattableString predicate)
	{
		string predicate2 = ParseFormattableString(predicate, out object[] args);
		return source.Last(predicate2, args);
	}

	public static dynamic LastOrDefaultInterpolated(this IQueryable source, ParsingConfig config, FormattableString predicate)
	{
		string predicate2 = ParseFormattableString(predicate, out object[] args);
		return source.LastOrDefault(config, predicate2, args);
	}

	public static dynamic LastOrDefaultInterpolated(this IQueryable source, FormattableString predicate)
	{
		string predicate2 = ParseFormattableString(predicate, out object[] args);
		return source.LastOrDefault(predicate2, args);
	}

	public static long LongCountInterpolated(this IQueryable source, ParsingConfig config, FormattableString predicate)
	{
		string predicate2 = ParseFormattableString(predicate, out object[] args);
		return source.LongCount(config, predicate2, args);
	}

	public static long LongCountInterpolated(this IQueryable source, FormattableString predicate)
	{
		string predicate2 = ParseFormattableString(predicate, out object[] args);
		return source.LongCount(predicate2, args);
	}

	public static object MaxInterpolated(this IQueryable source, ParsingConfig config, FormattableString predicate)
	{
		string predicate2 = ParseFormattableString(predicate, out object[] args);
		return source.Max(config, predicate2, args);
	}

	public static object MaxInterpolated(this IQueryable source, FormattableString predicate)
	{
		string predicate2 = ParseFormattableString(predicate, out object[] args);
		return source.Max(predicate2, args);
	}

	public static object MinInterpolated(this IQueryable source, ParsingConfig config, FormattableString predicate)
	{
		string predicate2 = ParseFormattableString(predicate, out object[] args);
		return source.Min(config, predicate2, args);
	}

	public static object MinInterpolated(this IQueryable source, FormattableString predicate)
	{
		string predicate2 = ParseFormattableString(predicate, out object[] args);
		return source.Min(predicate2, args);
	}

	public static IQueryable SelectInterpolated(this IQueryable source, ParsingConfig config, FormattableString selector)
	{
		string selector2 = ParseFormattableString(selector, out object[] args);
		return source.Select(config, selector2, args);
	}

	public static IQueryable SelectInterpolated(this IQueryable source, ParsingConfig config, Type resultType, FormattableString selector)
	{
		string selector2 = ParseFormattableString(selector, out object[] args);
		return source.Select(config, resultType, selector2, args);
	}

	public static IQueryable SelectInterpolated(this IQueryable source, FormattableString selector)
	{
		string selector2 = ParseFormattableString(selector, out object[] args);
		return source.Select(selector2, args);
	}

	public static IQueryable<TResult> SelectInterpolated<TResult>(this IQueryable source, ParsingConfig config, FormattableString selector)
	{
		string selector2 = ParseFormattableString(selector, out object[] args);
		return source.Select<TResult>(config, selector2, args);
	}

	public static IQueryable<TResult> SelectInterpolated<TResult>(this IQueryable source, FormattableString selector)
	{
		string selector2 = ParseFormattableString(selector, out object[] args);
		return source.Select<TResult>(selector2, args);
	}

	public static IQueryable SelectManyInterpolated(this IQueryable source, ParsingConfig config, FormattableString collectionSelector, FormattableString resultSelector)
	{
		string collectionSelector2 = ParseFormattableString(collectionSelector, out object[] args);
		string resultSelector2 = ParseFormattableString(resultSelector, out object[] args2);
		return source.SelectMany(config, collectionSelector2, resultSelector2, args, args2);
	}

	public static IQueryable SelectManyInterpolated(this IQueryable source, ParsingConfig config, FormattableString selector)
	{
		string selector2 = ParseFormattableString(selector, out object[] args);
		return source.SelectMany(config, selector2, args);
	}

	public static IQueryable SelectManyInterpolated(this IQueryable source, ParsingConfig config, Type resultType, FormattableString selector)
	{
		string selector2 = ParseFormattableString(selector, out object[] args);
		return source.SelectMany(config, resultType, selector2, args);
	}

	public static IQueryable SelectManyInterpolated(this IQueryable source, FormattableString collectionSelector, FormattableString resultSelector)
	{
		string selector = ParseFormattableString(collectionSelector, out object[] args);
		string text = ParseFormattableString(resultSelector, out object[] args2);
		return source.SelectMany(selector, args, text, args2);
	}

	public static IQueryable SelectManyInterpolated(this IQueryable source, FormattableString selector)
	{
		string selector2 = ParseFormattableString(selector, out object[] args);
		return source.SelectMany(selector2, args);
	}

	public static IQueryable SelectManyInterpolated(this IQueryable source, Type resultType, FormattableString selector)
	{
		string selector2 = ParseFormattableString(selector, out object[] args);
		return source.SelectMany(resultType, selector2, args);
	}

	public static IQueryable<TResult> SelectManyInterpolated<TResult>(this IQueryable source, ParsingConfig config, FormattableString selector)
	{
		string selector2 = ParseFormattableString(selector, out object[] args);
		return source.SelectMany<TResult>(config, selector2, args);
	}

	public static IQueryable<TResult> SelectManyInterpolated<TResult>(this IQueryable source, FormattableString selector)
	{
		string selector2 = ParseFormattableString(selector, out object[] args);
		return source.SelectMany<TResult>(selector2, args);
	}

	public static IOrderedQueryable OrderByInterpolated(this IQueryable source, ParsingConfig config, FormattableString ordering, IComparer comparer)
	{
		string ordering2 = ParseFormattableString(ordering, out object[] args);
		return source.OrderBy(config, ordering2, comparer, args);
	}

	public static IOrderedQueryable OrderByInterpolated(this IQueryable source, ParsingConfig config, FormattableString ordering)
	{
		string ordering2 = ParseFormattableString(ordering, out object[] args);
		return source.OrderBy(config, ordering2, args);
	}

	public static IOrderedQueryable OrderByInterpolated(this IQueryable source, FormattableString ordering, IComparer comparer)
	{
		string ordering2 = ParseFormattableString(ordering, out object[] args);
		return source.OrderBy(ordering2, comparer, args);
	}

	public static IOrderedQueryable OrderByInterpolated(this IQueryable source, FormattableString ordering)
	{
		string ordering2 = ParseFormattableString(ordering, out object[] args);
		return source.OrderBy(ordering2, args);
	}

	public static IOrderedQueryable<TSource> OrderByInterpolated<TSource>(this IQueryable<TSource> source, ParsingConfig config, FormattableString ordering, IComparer comparer)
	{
		string ordering2 = ParseFormattableString(ordering, out object[] args);
		return source.OrderBy(config, ordering2, comparer, args);
	}

	public static IOrderedQueryable<TSource> OrderByInterpolated<TSource>(this IQueryable<TSource> source, ParsingConfig config, FormattableString ordering)
	{
		string ordering2 = ParseFormattableString(ordering, out object[] args);
		return source.OrderBy(config, ordering2, args);
	}

	public static IOrderedQueryable<TSource> OrderByInterpolated<TSource>(this IQueryable<TSource> source, FormattableString ordering, IComparer comparer)
	{
		string ordering2 = ParseFormattableString(ordering, out object[] args);
		return source.OrderBy(ordering2, comparer, args);
	}

	public static IOrderedQueryable<TSource> OrderByInterpolated<TSource>(this IQueryable<TSource> source, FormattableString ordering)
	{
		string ordering2 = ParseFormattableString(ordering, out object[] args);
		return source.OrderBy(ordering2, args);
	}

	public static IOrderedQueryable ThenByInterpolated(this IOrderedQueryable source, ParsingConfig config, FormattableString ordering, IComparer comparer)
	{
		string ordering2 = ParseFormattableString(ordering, out object[] args);
		return source.ThenBy(config, ordering2, comparer, args);
	}

	public static IOrderedQueryable ThenByInterpolated(this IOrderedQueryable source, ParsingConfig config, FormattableString ordering)
	{
		string ordering2 = ParseFormattableString(ordering, out object[] args);
		return source.ThenBy(config, ordering2, args);
	}

	public static IOrderedQueryable ThenByInterpolated(this IOrderedQueryable source, FormattableString ordering, IComparer comparer)
	{
		string ordering2 = ParseFormattableString(ordering, out object[] args);
		return source.ThenBy(ordering2, comparer, args);
	}

	public static IOrderedQueryable ThenByInterpolated(this IOrderedQueryable source, FormattableString ordering)
	{
		string ordering2 = ParseFormattableString(ordering, out object[] args);
		return source.ThenBy(ordering2, args);
	}

	public static IOrderedQueryable<TSource> ThenByInterpolated<TSource>(this IOrderedQueryable<TSource> source, ParsingConfig config, FormattableString ordering, IComparer comparer)
	{
		string ordering2 = ParseFormattableString(ordering, out object[] args);
		return source.ThenBy(config, ordering2, comparer, args);
	}

	public static IOrderedQueryable<TSource> ThenByInterpolated<TSource>(this IOrderedQueryable<TSource> source, ParsingConfig config, FormattableString ordering)
	{
		string ordering2 = ParseFormattableString(ordering, out object[] args);
		return source.ThenBy(config, ordering2, args);
	}

	public static IOrderedQueryable<TSource> ThenByInterpolated<TSource>(this IOrderedQueryable<TSource> source, FormattableString ordering, IComparer comparer)
	{
		string ordering2 = ParseFormattableString(ordering, out object[] args);
		return source.ThenBy(ordering2, comparer, args);
	}

	public static IOrderedQueryable<TSource> ThenByInterpolated<TSource>(this IOrderedQueryable<TSource> source, FormattableString ordering)
	{
		string ordering2 = ParseFormattableString(ordering, out object[] args);
		return source.ThenBy(ordering2, args);
	}

	private static string ParseFormattableString(FormattableString predicate, out object?[] args)
	{
		args = predicate.GetArguments();
		return ReplaceArgumentsRegex.Replace(predicate.Format, "@$1");
	}
}
