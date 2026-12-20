#define TRACE
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.Linq.Dynamic.Core.Exceptions;
using System.Linq.Dynamic.Core.Parser;
using System.Linq.Dynamic.Core.Util;
using System.Linq.Dynamic.Core.Validation;
using System.Linq.Expressions;
using System.Reflection;

namespace System.Linq.Dynamic.Core;

internal static class DynamicQueryableExtensions
{
	private static readonly TraceSource TraceSource = new TraceSource("DynamicQueryableExtensions");

	private static readonly MethodInfo _AllPredicate = QueryableMethodFinder.GetMethod("All", 1);

	private static readonly MethodInfo _any = QueryableMethodFinder.GetMethod("Any");

	private static readonly MethodInfo _anyPredicate = QueryableMethodFinder.GetMethod("Any", 1);

	private static readonly MethodInfo _cast = QueryableMethodFinder.GetGenericMethod("Cast");

	private static readonly MethodInfo _count = QueryableMethodFinder.GetMethod("Count");

	private static readonly MethodInfo _countPredicate = QueryableMethodFinder.GetMethod("Count", 1);

	private static readonly MethodInfo _defaultIfEmpty = QueryableMethodFinder.GetMethod("DefaultIfEmpty");

	private static readonly MethodInfo _defaultIfEmptyWithParam = QueryableMethodFinder.GetMethod("DefaultIfEmpty", 1);

	private static readonly MethodInfo _distinct = QueryableMethodFinder.GetMethod("Distinct");

	private static readonly MethodInfo _first = QueryableMethodFinder.GetMethod("First");

	private static readonly MethodInfo _firstPredicate = QueryableMethodFinder.GetMethod("First", 1);

	private static readonly MethodInfo _firstOrDefault = QueryableMethodFinder.GetMethod("FirstOrDefault");

	private static readonly MethodInfo _firstOrDefaultPredicate = QueryableMethodFinder.GetMethodWithExpressionParameter("FirstOrDefault");

	private static readonly MethodInfo _last = QueryableMethodFinder.GetMethod("Last");

	private static readonly MethodInfo _lastPredicate = QueryableMethodFinder.GetMethodWithExpressionParameter("Last");

	private static readonly MethodInfo _lastDefault = QueryableMethodFinder.GetMethod("LastOrDefault");

	private static readonly MethodInfo _lastDefaultPredicate = QueryableMethodFinder.GetMethodWithExpressionParameter("LastOrDefault");

	private static readonly MethodInfo _longCount = QueryableMethodFinder.GetMethod("LongCount");

	private static readonly MethodInfo _longCountPredicate = QueryableMethodFinder.GetMethodWithExpressionParameter("LongCount");

	private static readonly MethodInfo _max = QueryableMethodFinder.GetMethod("Max");

	private static readonly MethodInfo _maxPredicate = QueryableMethodFinder.GetMethodWithExpressionParameter("Max");

	private static readonly MethodInfo _min = QueryableMethodFinder.GetMethod("Min");

	private static readonly MethodInfo _minPredicate = QueryableMethodFinder.GetMethodWithExpressionParameter("Min");

	private static readonly MethodInfo _ofType = QueryableMethodFinder.GetGenericMethod("OfType");

	private static readonly MethodInfo _singlePredicate = QueryableMethodFinder.GetMethodWithExpressionParameter("Single");

	private static readonly MethodInfo _singleDefaultPredicate = QueryableMethodFinder.GetMethodWithExpressionParameter("SingleOrDefault");

	private static readonly MethodInfo _skip = QueryableMethodFinder.GetMethod("Skip", 1);

	private static readonly MethodInfo _skipWhilePredicate = QueryableMethodFinder.GetMethodWithExpressionParameter("SkipWhile");

	private static readonly MethodInfo _take = QueryableMethodFinder.GetMethodWithIntParameter("Take");

	private static readonly MethodInfo _takeWhilePredicate = QueryableMethodFinder.GetMethodWithExpressionParameter("TakeWhile");

	private static Expression OptimizeExpression(Expression expression)
	{
		if (ExtensibilityPoint.QueryOptimizer != null)
		{
			Expression expression2 = ExtensibilityPoint.QueryOptimizer(expression);
			if (expression2 != expression)
			{
				TraceSource.TraceEvent(TraceEventType.Verbose, 0, "Expression before : {0}", expression);
				TraceSource.TraceEvent(TraceEventType.Verbose, 0, "Expression after  : {0}", expression2);
			}
			return expression2;
		}
		return expression;
	}

	public static object Aggregate(this IQueryable source, string function, string member)
	{
		Check.NotNull(source, "source");
		Check.NotEmpty(function, "function");
		Check.NotEmpty(member, "member");
		PropertyInfo property = source.ElementType.GetProperty(member);
		ParameterExpression parameterExpression = ParameterExpressionHelper.CreateParameterExpression(source.ElementType, "s");
		Expression expression = Expression.Lambda(Expression.MakeMemberAccess(parameterExpression, property), parameterExpression);
		MethodInfo[] source2 = (from x in typeof(Queryable).GetMethods()
			where x.Name == function && x.IsGenericMethod
			select x).ToArray();
		MethodInfo methodInfo = source2.SingleOrDefault((MethodInfo m) =>
		{
			ParameterInfo parameterInfo = m.GetParameters().LastOrDefault();
			return parameterInfo != null && TypeHelper.GetUnderlyingType(parameterInfo.ParameterType) == property.PropertyType;
		});
		if (methodInfo != null)
		{
			return source.Provider.Execute(Expression.Call(null, methodInfo.MakeGenericMethod(source.ElementType), new Expression[2]
			{
				source.Expression,
				Expression.Quote(expression)
			}));
		}
		methodInfo = source2.SingleOrDefault((MethodInfo m) => m.Name == function && m.GetGenericArguments().Length == 2);
		return source.Provider.Execute(Expression.Call(null, methodInfo.MakeGenericMethod(source.ElementType, property.PropertyType), new Expression[2]
		{
			source.Expression,
			Expression.Quote(expression)
		}));
	}

	public static bool All(this IQueryable source, string predicate, params object?[] args)
	{
		return source.All(ParsingConfig.Default, predicate, args);
	}

	public static bool All(this IQueryable source, ParsingConfig config, string predicate, params object?[] args)
	{
		Check.NotNull(source, "source");
		Check.NotNull(config, "config");
		Check.NotEmpty(predicate, "predicate");
		Check.Args(args, "args");
		bool createParameterCtor = SupportsLinqToObjects(config, source);
		LambdaExpression expression = DynamicExpressionParser.ParseLambda(config, createParameterCtor, source.ElementType, null, predicate, args);
		return Execute<bool>(_AllPredicate, source, Expression.Quote(expression));
	}

	public static bool Any(this IQueryable source)
	{
		return Execute<bool>(_any, Check.NotNull(source, "source"));
	}

	public static bool Any(this IQueryable source, ParsingConfig config, string predicate, params object?[] args)
	{
		Check.NotNull(source, "source");
		Check.NotNull(config, "config");
		Check.NotEmpty(predicate, "predicate");
		Check.Args(args, "args");
		bool createParameterCtor = SupportsLinqToObjects(config, source);
		LambdaExpression expression = DynamicExpressionParser.ParseLambda(config, createParameterCtor, source.ElementType, null, predicate, args);
		return Execute<bool>(_anyPredicate, source, expression);
	}

	public static bool Any(this IQueryable source, string predicate, params object?[] args)
	{
		return source.Any(ParsingConfig.Default, predicate, args);
	}

	public static bool Any(this IQueryable source, LambdaExpression lambda)
	{
		Check.NotNull(source, "source");
		Check.NotNull(lambda, "lambda");
		return Execute<bool>(_anyPredicate, source, lambda);
	}

	public static double Average(this IQueryable source)
	{
		Check.NotNull(source, "source");
		return Execute<double>(QueryableMethodFinder.GetMethod("Average", source.ElementType, typeof(double)), source);
	}

	public static double Average(this IQueryable source, ParsingConfig config, string predicate, params object?[] args)
	{
		Check.NotNull(source, "source");
		Check.NotNull(config, "config");
		Check.NotEmpty(predicate, "predicate");
		Check.Args(args, "args");
		bool createParameterCtor = SupportsLinqToObjects(config, source);
		LambdaExpression lambda = DynamicExpressionParser.ParseLambda(config, createParameterCtor, source.ElementType, null, predicate, args);
		return source.Average(lambda);
	}

	public static double Average(this IQueryable source, string predicate, params object?[] args)
	{
		return source.Average(ParsingConfig.Default, predicate, args);
	}

	public static double Average(this IQueryable source, LambdaExpression lambda)
	{
		Check.NotNull(source, "source");
		Check.NotNull(lambda, "lambda");
		return Execute<double>(QueryableMethodFinder.GetMethod("Average", lambda.GetReturnType(), typeof(double), 1), source, lambda);
	}

	public static IEnumerable<dynamic> AsDynamicEnumerable(this IQueryable source)
	{
		foreach (object item in source)
		{
			yield return item;
		}
	}

	public static IQueryable Cast(this IQueryable source, Type type)
	{
		Check.NotNull(source, "source");
		Check.NotNull(type, "type");
		Expression expression = OptimizeExpression(Expression.Call(null, _cast.MakeGenericMethod(type), source.Expression));
		return source.Provider.CreateQuery(expression);
	}

	public static IQueryable Cast(this IQueryable source, ParsingConfig config, string typeName)
	{
		Check.NotNull(source, "source");
		Check.NotNull(config, "config");
		Check.NotEmpty(typeName, "typeName");
		if (!new TypeFinder(config, new KeywordsHelper(config)).TryFindTypeByName(typeName, null, forceUseCustomTypeProvider: true, out Type type))
		{
			throw new ParseException(string.Format(CultureInfo.CurrentCulture, "Type '{0}' not found", typeName));
		}
		return source.Cast(type);
	}

	public static IQueryable Cast(this IQueryable source, string typeName)
	{
		return source.Cast(ParsingConfig.Default, typeName);
	}

	public static int Count(this IQueryable source)
	{
		Check.NotNull(source, "source");
		return Execute<int>(_count, source);
	}

	public static int Count(this IQueryable source, ParsingConfig config, string predicate, params object?[] args)
	{
		Check.NotNull(source, "source");
		Check.NotNull(config, "config");
		Check.NotEmpty(predicate, "predicate");
		Check.Args(args, "args");
		bool createParameterCtor = SupportsLinqToObjects(config, source);
		LambdaExpression expression = DynamicExpressionParser.ParseLambda(config, createParameterCtor, source.ElementType, null, predicate, args);
		return Execute<int>(_countPredicate, source, expression);
	}

	public static int Count(this IQueryable source, string predicate, params object?[] args)
	{
		return source.Count(ParsingConfig.Default, predicate, args);
	}

	public static int Count(this IQueryable source, LambdaExpression lambda)
	{
		Check.NotNull(source, "source");
		Check.NotNull(lambda, "lambda");
		return Execute<int>(_countPredicate, source, lambda);
	}

	public static IQueryable DefaultIfEmpty(this IQueryable source)
	{
		Check.NotNull(source, "source");
		return CreateQuery(_defaultIfEmpty, source);
	}

	public static IQueryable DefaultIfEmpty(this IQueryable source, object? defaultValue)
	{
		Check.NotNull(source, "source");
		return CreateQuery(_defaultIfEmptyWithParam, source, Expression.Constant(defaultValue));
	}

	public static IQueryable Distinct(this IQueryable source)
	{
		Check.NotNull(source, "source");
		return CreateQuery(_distinct, source);
	}

	public static dynamic First(this IQueryable source)
	{
		Check.NotNull(source, "source");
		return Execute(_first, source);
	}

	public static dynamic First(this IQueryable source, ParsingConfig config, string predicate, params object?[] args)
	{
		Check.NotNull(source, "source");
		Check.NotNull(config, "config");
		Check.NotEmpty(predicate, "predicate");
		Check.Args(args, "args");
		bool createParameterCtor = SupportsLinqToObjects(config, source);
		LambdaExpression expression = DynamicExpressionParser.ParseLambda(config, createParameterCtor, source.ElementType, null, predicate, args);
		return Execute(_firstPredicate, source, expression);
	}

	public static dynamic First(this IQueryable source, string predicate, params object?[] args)
	{
		return source.First(ParsingConfig.Default, predicate, args);
	}

	public static dynamic First(this IQueryable source, LambdaExpression lambda)
	{
		Check.NotNull(source, "source");
		return Execute(_firstPredicate, source, lambda);
	}

	public static dynamic FirstOrDefault(this IQueryable source)
	{
		Check.NotNull(source, "source");
		return Execute(_firstOrDefault, source);
	}

	public static dynamic FirstOrDefault(this IQueryable source, ParsingConfig config, string predicate, params object?[] args)
	{
		Check.NotNull(source, "source");
		Check.NotNull(config, "config");
		Check.NotEmpty(predicate, "predicate");
		Check.Args(args, "args");
		bool createParameterCtor = SupportsLinqToObjects(config, source);
		LambdaExpression expression = DynamicExpressionParser.ParseLambda(config, createParameterCtor, source.ElementType, null, predicate, args);
		return Execute(_firstOrDefaultPredicate, source, expression);
	}

	public static dynamic FirstOrDefault(this IQueryable source, string predicate, params object?[] args)
	{
		return source.FirstOrDefault(ParsingConfig.Default, predicate, args);
	}

	public static dynamic FirstOrDefault(this IQueryable source, LambdaExpression lambda)
	{
		Check.NotNull(source, "source");
		return Execute(_firstOrDefaultPredicate, source, lambda);
	}

	public static IQueryable GroupBy(this IQueryable source, ParsingConfig config, string keySelector, string resultSelector, object[] args)
	{
		return InternalGroupBy(source, config, keySelector, resultSelector, null, args);
	}

	public static IQueryable GroupBy(this IQueryable source, ParsingConfig config, string keySelector, string resultSelector, IEqualityComparer? equalityComparer, object[]? args)
	{
		return InternalGroupBy(source, config, keySelector, resultSelector, equalityComparer, args);
	}

	internal static IQueryable InternalGroupBy(IQueryable source, ParsingConfig config, string keySelector, string resultSelector, IEqualityComparer? equalityComparer, object[]? args)
	{
		Check.NotNull(source, "source");
		Check.NotNull(config, "config");
		Check.NotEmpty(keySelector, "keySelector");
		Check.NotEmpty(resultSelector, "resultSelector");
		Check.Args(args, "args");
		bool createParameterCtor = config.EvaluateGroupByAtDatabase || SupportsLinqToObjects(config, source);
		LambdaExpression lambdaExpression = DynamicExpressionParser.ParseLambda(config, createParameterCtor, source.ElementType, null, keySelector, args);
		LambdaExpression lambdaExpression2 = DynamicExpressionParser.ParseLambda(config, createParameterCtor, source.ElementType, null, resultSelector, args);
		Expression expression;
		if (equalityComparer == null)
		{
			expression = OptimizeExpression(Expression.Call(typeof(Queryable), "GroupBy", new Type[3]
			{
				source.ElementType,
				lambdaExpression.Body.Type,
				lambdaExpression2.Body.Type
			}, source.Expression, Expression.Quote(lambdaExpression), Expression.Quote(lambdaExpression2)));
		}
		else
		{
			Type type = typeof(IEqualityComparer<>).MakeGenericType(lambdaExpression.Body.Type);
			expression = OptimizeExpression(Expression.Call(typeof(Queryable), "GroupBy", new Type[3]
			{
				source.ElementType,
				lambdaExpression.Body.Type,
				lambdaExpression2.Body.Type
			}, source.Expression, Expression.Quote(lambdaExpression), Expression.Quote(lambdaExpression2), Expression.Constant(equalityComparer, type)));
		}
		return source.Provider.CreateQuery(expression);
	}

	public static IQueryable GroupBy(this IQueryable source, string keySelector, string resultSelector, object[] args)
	{
		return source.GroupBy(ParsingConfig.Default, keySelector, resultSelector, args);
	}

	public static IQueryable GroupBy(this IQueryable source, string keySelector, string resultSelector, IEqualityComparer equalityComparer, object[] args)
	{
		return source.GroupBy(ParsingConfig.Default, keySelector, resultSelector, equalityComparer, args);
	}

	public static IQueryable GroupBy(this IQueryable source, ParsingConfig config, string keySelector, string resultSelector)
	{
		return source.GroupBy(config, keySelector, resultSelector, null, null);
	}

	public static IQueryable GroupBy(this IQueryable source, string keySelector, string resultSelector)
	{
		return source.GroupBy(ParsingConfig.Default, keySelector, resultSelector);
	}

	public static IQueryable GroupBy(this IQueryable source, ParsingConfig config, string keySelector, string resultSelector, IEqualityComparer equalityComparer)
	{
		return InternalGroupBy(source, config, keySelector, resultSelector, equalityComparer, null);
	}

	public static IQueryable GroupBy(this IQueryable source, string keySelector, string resultSelector, IEqualityComparer equalityComparer)
	{
		return source.GroupBy(ParsingConfig.Default, keySelector, resultSelector, equalityComparer);
	}

	public static IQueryable GroupBy(this IQueryable source, ParsingConfig config, string keySelector, params object[]? args)
	{
		return InternalGroupBy(source, config, keySelector, null, args);
	}

	public static IQueryable GroupBy(this IQueryable source, ParsingConfig config, string keySelector, IEqualityComparer equalityComparer, params object[]? args)
	{
		return InternalGroupBy(source, config, keySelector, equalityComparer, args);
	}

	internal static IQueryable InternalGroupBy(IQueryable source, ParsingConfig config, string keySelector, IEqualityComparer? equalityComparer, params object[]? args)
	{
		Check.NotNull(source, "source");
		Check.NotNull(config, "config");
		Check.NotEmpty(keySelector, "keySelector");
		Check.Args(args, "args");
		bool createParameterCtor = config.EvaluateGroupByAtDatabase || SupportsLinqToObjects(config, source);
		LambdaExpression lambdaExpression = DynamicExpressionParser.ParseLambda(config, createParameterCtor, source.ElementType, null, keySelector, args);
		Expression expression;
		if (equalityComparer == null)
		{
			expression = OptimizeExpression(Expression.Call(typeof(Queryable), "GroupBy", new Type[2]
			{
				source.ElementType,
				lambdaExpression.Body.Type
			}, source.Expression, Expression.Quote(lambdaExpression)));
		}
		else
		{
			Type type = typeof(IEqualityComparer<>).MakeGenericType(lambdaExpression.Body.Type);
			expression = OptimizeExpression(Expression.Call(typeof(Queryable), "GroupBy", new Type[2]
			{
				source.ElementType,
				lambdaExpression.Body.Type
			}, source.Expression, Expression.Quote(lambdaExpression), Expression.Constant(equalityComparer, type)));
		}
		return source.Provider.CreateQuery(expression);
	}

	public static IQueryable GroupBy(this IQueryable source, string keySelector, params object[]? args)
	{
		return source.GroupBy(ParsingConfig.Default, keySelector, args);
	}

	public static IQueryable GroupBy(this IQueryable source, string keySelector, IEqualityComparer equalityComparer, params object[]? args)
	{
		return source.GroupBy(ParsingConfig.Default, keySelector, equalityComparer, args);
	}

	public static IEnumerable<GroupResult> GroupByMany<TElement>(this IEnumerable<TElement> source, ParsingConfig config, params string[] keySelectors)
	{
		Check.NotNull(source, "source");
		Check.NotNull(config, "config");
		Check.HasNoNulls(keySelectors, "keySelectors");
		List<Func<TElement, object>> list = new List<Func<TElement, object>>(keySelectors.Length);
		bool createParameterCtor = true;
		foreach (string expression in keySelectors)
		{
			LambdaExpression lambdaExpression = DynamicExpressionParser.ParseLambda(config, createParameterCtor, typeof(TElement), typeof(object), expression);
			list.Add((Func<TElement, object>)lambdaExpression.Compile());
		}
		return GroupByManyInternal(source, list.ToArray(), 0);
	}

	public static IEnumerable<GroupResult> GroupByMany<TElement>(this IEnumerable<TElement> source, params string[] keySelectors)
	{
		return source.GroupByMany(ParsingConfig.Default, keySelectors);
	}

	public static IEnumerable<GroupResult> GroupByMany<TElement>(this IEnumerable<TElement> source, params Func<TElement, object>[] keySelectors)
	{
		Check.NotNull(source, "source");
		Check.HasNoNulls(keySelectors, "keySelectors");
		return GroupByManyInternal(source, keySelectors, 0);
	}

	private static IEnumerable<GroupResult> GroupByManyInternal<TElement>(IEnumerable<TElement> source, Func<TElement, object>[] keySelectors, int currentSelector)
	{
		if (currentSelector >= keySelectors.Length)
		{
			return null;
		}
		Func<TElement, object> keySelector = keySelectors[currentSelector];
		return from g in source.GroupBy(keySelector)
			select new GroupResult
			{
				Key = g.Key,
				Count = g.Count(),
				Items = g,
				Subgroups = GroupByManyInternal(g, keySelectors, currentSelector + 1)
			};
	}

	public static IQueryable GroupJoin(this IQueryable outer, ParsingConfig config, IEnumerable inner, string outerKeySelector, string innerKeySelector, string resultSelector, params object?[] args)
	{
		Check.NotNull(outer, "outer");
		Check.NotNull(config, "config");
		Check.NotNull(inner, "inner");
		Check.NotEmpty(outerKeySelector, "outerKeySelector");
		Check.NotEmpty(innerKeySelector, "innerKeySelector");
		Check.NotEmpty(resultSelector, "resultSelector");
		Check.Args(args, "args");
		Type elementType = outer.ElementType;
		Type elementType2 = inner.AsQueryable().ElementType;
		bool createParameterCtor = config.EvaluateGroupByAtDatabase || SupportsLinqToObjects(config, outer);
		LambdaExpression outerSelectorLambda = DynamicExpressionParser.ParseLambda(config, createParameterCtor, elementType, null, outerKeySelector, args);
		LambdaExpression innerSelectorLambda = DynamicExpressionParser.ParseLambda(config, createParameterCtor, elementType2, null, innerKeySelector, args);
		CheckOuterAndInnerTypes(config, createParameterCtor, elementType, elementType2, outerKeySelector, innerKeySelector, ref outerSelectorLambda, ref innerSelectorLambda, args);
		ParameterExpression[] parameters = new ParameterExpression[2]
		{
			ParameterExpressionHelper.CreateParameterExpression(elementType, "outer"),
			ParameterExpressionHelper.CreateParameterExpression(typeof(IEnumerable<>).MakeGenericType(elementType2), "inner")
		};
		LambdaExpression lambdaExpression = DynamicExpressionParser.ParseLambda(config, createParameterCtor, parameters, null, resultSelector, args);
		return outer.Provider.CreateQuery(Expression.Call(typeof(Queryable), "GroupJoin", new Type[4]
		{
			outer.ElementType,
			elementType2,
			outerSelectorLambda.Body.Type,
			lambdaExpression.Body.Type
		}, outer.Expression, inner.AsQueryable().Expression, Expression.Quote(outerSelectorLambda), Expression.Quote(innerSelectorLambda), Expression.Quote(lambdaExpression)));
	}

	public static IQueryable GroupJoin(this IQueryable outer, IEnumerable inner, string outerKeySelector, string innerKeySelector, string resultSelector, params object?[] args)
	{
		return outer.GroupJoin(ParsingConfig.Default, inner, outerKeySelector, innerKeySelector, resultSelector, args);
	}

	public static IQueryable Join(this IQueryable outer, ParsingConfig config, IEnumerable inner, string outerKeySelector, string innerKeySelector, string resultSelector, params object?[] args)
	{
		Check.NotNull(outer, "outer");
		Check.NotNull(config, "config");
		Check.NotNull(inner, "inner");
		Check.NotEmpty(outerKeySelector, "outerKeySelector");
		Check.NotEmpty(innerKeySelector, "innerKeySelector");
		Check.NotEmpty(resultSelector, "resultSelector");
		Check.Args(args, "args");
		Type elementType = outer.ElementType;
		Type elementType2 = inner.AsQueryable().ElementType;
		bool createParameterCtor = config.EvaluateGroupByAtDatabase || SupportsLinqToObjects(config, outer);
		LambdaExpression outerSelectorLambda = DynamicExpressionParser.ParseLambda(config, createParameterCtor, elementType, null, outerKeySelector, args);
		LambdaExpression innerSelectorLambda = DynamicExpressionParser.ParseLambda(config, createParameterCtor, elementType2, null, innerKeySelector, args);
		CheckOuterAndInnerTypes(config, createParameterCtor, elementType, elementType2, outerKeySelector, innerKeySelector, ref outerSelectorLambda, ref innerSelectorLambda, args);
		ParameterExpression[] parameters = new ParameterExpression[2]
		{
			ParameterExpressionHelper.CreateParameterExpression(elementType, "outer"),
			ParameterExpressionHelper.CreateParameterExpression(elementType2, "inner")
		};
		LambdaExpression lambdaExpression = DynamicExpressionParser.ParseLambda(config, createParameterCtor, parameters, null, resultSelector, args);
		Expression expression = OptimizeExpression(Expression.Call(typeof(Queryable), "Join", new Type[4]
		{
			elementType,
			elementType2,
			outerSelectorLambda.Body.Type,
			lambdaExpression.Body.Type
		}, outer.Expression, inner.AsQueryable().Expression, Expression.Quote(outerSelectorLambda), Expression.Quote(innerSelectorLambda), Expression.Quote(lambdaExpression)));
		return outer.Provider.CreateQuery(expression);
	}

	public static IQueryable Join(this IQueryable outer, IEnumerable inner, string outerKeySelector, string innerKeySelector, string resultSelector, params object?[] args)
	{
		return outer.Join(ParsingConfig.Default, inner, outerKeySelector, innerKeySelector, resultSelector, args);
	}

	public static IQueryable<TElement> Join<TElement>(this IQueryable<TElement> outer, ParsingConfig config, IEnumerable<TElement> inner, string outerKeySelector, string innerKeySelector, string resultSelector, params object?[] args)
	{
		return (IQueryable<TElement>)((IQueryable)outer).Join(config, (IEnumerable)inner, outerKeySelector, innerKeySelector, resultSelector, args);
	}

	public static IQueryable<TElement> Join<TElement>(this IQueryable<TElement> outer, IEnumerable<TElement> inner, string outerKeySelector, string innerKeySelector, string resultSelector, params object?[] args)
	{
		return outer.Join(ParsingConfig.Default, inner, outerKeySelector, innerKeySelector, resultSelector, args);
	}

	public static dynamic Last(this IQueryable source)
	{
		Check.NotNull(source, "source");
		return Execute(_last, source);
	}

	public static dynamic Last(this IQueryable source, ParsingConfig config, string predicate, params object?[] args)
	{
		Check.NotNull(source, "source");
		Check.NotNull(config, "config");
		Check.NotEmpty(predicate, "predicate");
		Check.Args(args, "args");
		bool createParameterCtor = SupportsLinqToObjects(config, source);
		LambdaExpression expression = DynamicExpressionParser.ParseLambda(config, createParameterCtor, source.ElementType, null, predicate, args);
		return Execute(_lastPredicate, source, expression);
	}

	public static dynamic Last(this IQueryable source, string predicate, params object?[] args)
	{
		return source.Last(ParsingConfig.Default, predicate, args);
	}

	public static dynamic Last(this IQueryable source, LambdaExpression lambda)
	{
		Check.NotNull(source, "source");
		return Execute(_lastPredicate, source, lambda);
	}

	public static dynamic LastOrDefault(this IQueryable source)
	{
		Check.NotNull(source, "source");
		return Execute(_lastDefault, source);
	}

	public static dynamic LastOrDefault(this IQueryable source, ParsingConfig config, string predicate, params object?[] args)
	{
		Check.NotNull(source, "source");
		Check.NotNull(config, "config");
		Check.NotEmpty(predicate, "predicate");
		Check.Args(args, "args");
		bool createParameterCtor = SupportsLinqToObjects(config, source);
		LambdaExpression expression = DynamicExpressionParser.ParseLambda(config, createParameterCtor, source.ElementType, null, predicate, args);
		return Execute(_lastDefaultPredicate, source, expression);
	}

	public static dynamic LastOrDefault(this IQueryable source, string predicate, params object?[] args)
	{
		return source.LastOrDefault(ParsingConfig.Default, predicate, args);
	}

	public static dynamic LastOrDefault(this IQueryable source, LambdaExpression lambda)
	{
		Check.NotNull(source, "source");
		return Execute(_lastDefaultPredicate, source, lambda);
	}

	public static long LongCount(this IQueryable source)
	{
		Check.NotNull(source, "source");
		return Execute<long>(_longCount, source);
	}

	public static long LongCount(this IQueryable source, ParsingConfig config, string predicate, params object?[] args)
	{
		Check.NotNull(source, "source");
		Check.NotNull(config, "config");
		Check.NotEmpty(predicate, "predicate");
		Check.Args(args, "args");
		bool createParameterCtor = SupportsLinqToObjects(config, source);
		LambdaExpression expression = DynamicExpressionParser.ParseLambda(config, createParameterCtor, source.ElementType, null, predicate, args);
		return Execute<long>(_longCountPredicate, source, expression);
	}

	public static long LongCount(this IQueryable source, string predicate, params object?[] args)
	{
		return source.LongCount(ParsingConfig.Default, predicate, args);
	}

	public static long LongCount(this IQueryable source, LambdaExpression lambda)
	{
		Check.NotNull(source, "source");
		Check.NotNull(lambda, "lambda");
		return Execute<long>(_longCountPredicate, source, lambda);
	}

	public static object Max(this IQueryable source)
	{
		Check.NotNull(source, "source");
		return Execute(_max, source);
	}

	public static object Max(this IQueryable source, ParsingConfig config, string predicate, params object?[] args)
	{
		Check.NotNull(source, "source");
		Check.NotNull(config, "config");
		Check.NotEmpty(predicate, "predicate");
		Check.Args(args, "args");
		bool createParameterCtor = SupportsLinqToObjects(config, source);
		LambdaExpression expression = DynamicExpressionParser.ParseLambda(config, createParameterCtor, source.ElementType, typeof(object), predicate, args);
		return Execute(_maxPredicate, source, expression);
	}

	public static object Max(this IQueryable source, string predicate, params object?[] args)
	{
		return source.Max(ParsingConfig.Default, predicate, args);
	}

	public static object Max(this IQueryable source, LambdaExpression lambda)
	{
		Check.NotNull(source, "source");
		return Execute(_maxPredicate, source, lambda);
	}

	public static object Min(this IQueryable source)
	{
		Check.NotNull(source, "source");
		return Execute(_min, source);
	}

	public static object Min(this IQueryable source, ParsingConfig config, string predicate, params object?[] args)
	{
		Check.NotNull(source, "source");
		Check.NotNull(config, "config");
		Check.NotEmpty(predicate, "predicate");
		Check.Args(args, "args");
		bool createParameterCtor = SupportsLinqToObjects(config, source);
		LambdaExpression expression = DynamicExpressionParser.ParseLambda(config, createParameterCtor, source.ElementType, typeof(object), predicate, args);
		return Execute(_minPredicate, source, expression);
	}

	public static object Min(this IQueryable source, string predicate, params object?[] args)
	{
		return source.Min(ParsingConfig.Default, predicate, args);
	}

	public static object Min(this IQueryable source, LambdaExpression lambda)
	{
		Check.NotNull(source, "source");
		return Execute(_minPredicate, source, lambda);
	}

	public static IQueryable OfType(this IQueryable source, Type type)
	{
		Check.NotNull(source, "source");
		Check.NotNull(type, "type");
		Expression expression = OptimizeExpression(Expression.Call(null, _ofType.MakeGenericMethod(type), source.Expression));
		return source.Provider.CreateQuery(expression);
	}

	public static IQueryable OfType(this IQueryable source, ParsingConfig config, string typeName)
	{
		Check.NotNull(source, "source");
		Check.NotNull(config, "config");
		Check.NotEmpty(typeName, "typeName");
		if (!new TypeFinder(config, new KeywordsHelper(config)).TryFindTypeByName(typeName, null, forceUseCustomTypeProvider: true, out Type type))
		{
			throw new ParseException(string.Format(CultureInfo.CurrentCulture, "Type '{0}' not found", typeName));
		}
		return source.OfType(type);
	}

	public static IQueryable OfType(this IQueryable source, string typeName)
	{
		return source.OfType(ParsingConfig.Default, typeName);
	}

	public static IOrderedQueryable<TSource> OrderBy<TSource>(this IQueryable<TSource> source, ParsingConfig config, string ordering, params object?[] args)
	{
		return (IOrderedQueryable<TSource>)((IQueryable)source).OrderBy(config, ordering, args);
	}

	public static IOrderedQueryable<TSource> OrderBy<TSource>(this IQueryable<TSource> source, string ordering, params object?[] args)
	{
		return source.OrderBy(ParsingConfig.Default, ordering, args);
	}

	public static IOrderedQueryable<TSource> OrderBy<TSource>(this IQueryable<TSource> source, ParsingConfig config, string ordering, IComparer comparer, params object?[] args)
	{
		return (IOrderedQueryable<TSource>)InternalOrderBy(source, config, ordering, comparer, args);
	}

	public static IOrderedQueryable<TSource> OrderBy<TSource>(this IQueryable<TSource> source, string ordering, IComparer comparer, params object?[] args)
	{
		return source.OrderBy(ParsingConfig.Default, ordering, comparer, args);
	}

	public static IOrderedQueryable OrderBy(this IQueryable source, ParsingConfig config, string ordering, params object?[] args)
	{
		Check.Args(args, "args");
		if (args.Length != 0 && args[0] != null && args[0].GetType().GetInterfaces().Any((Type i) => i.Name.Contains("IComparer`1")))
		{
			return InternalOrderBy(source, config, ordering, args[0], args);
		}
		return InternalOrderBy(source, config, ordering, null, args);
	}

	public static IOrderedQueryable OrderBy(this IQueryable source, ParsingConfig config, string ordering, IComparer comparer, params object?[] args)
	{
		return InternalOrderBy(source, config, ordering, comparer, args);
	}

	public static IOrderedQueryable OrderBy(this IQueryable source, string ordering, params object?[] args)
	{
		return source.OrderBy(ParsingConfig.Default, ordering, args);
	}

	public static IOrderedQueryable OrderBy(this IQueryable source, string ordering, IComparer comparer, params object?[] args)
	{
		return source.OrderBy(ParsingConfig.Default, ordering, comparer, args);
	}

	internal static IOrderedQueryable InternalOrderBy(IQueryable source, ParsingConfig config, string ordering, object? comparer, params object?[] args)
	{
		Check.NotNull(source, "source");
		Check.NotNull(config, "config");
		Check.NotEmpty(ordering, "ordering");
		Check.Args(args, "args");
		ParameterExpression[] parameters = new ParameterExpression[1] { ParameterExpressionHelper.CreateParameterExpression(source.ElementType, string.Empty, config.RenameEmptyParameterExpressionNames) };
		IList<DynamicOrdering> list = new ExpressionParser(parameters, ordering, args, config, usedForOrderBy: true).ParseOrdering();
		Expression expression = source.Expression;
		foreach (DynamicOrdering item in list)
		{
			if (comparer == null)
			{
				expression = Expression.Call(typeof(Queryable), item.MethodName, new Type[2]
				{
					source.ElementType,
					item.Selector.Type
				}, expression, Expression.Quote(Expression.Lambda(item.Selector, parameters)));
			}
			else
			{
				Type type = typeof(IComparer<>).MakeGenericType(item.Selector.Type);
				ConstantExpression constantExpression = ((!type.IsInstanceOfType(comparer)) ? Expression.Constant(Activator.CreateInstance(DynamicClassFactory.CreateGenericComparerType(type, comparer.GetType())), type) : Expression.Constant(comparer, type));
				expression = Expression.Call(typeof(Queryable), item.MethodName, new Type[2]
				{
					source.ElementType,
					item.Selector.Type
				}, expression, Expression.Quote(Expression.Lambda(item.Selector, parameters)), constantExpression);
			}
		}
		Expression expression2 = OptimizeExpression(expression);
		return (IOrderedQueryable)source.Provider.CreateQuery(expression2);
	}

	public static IQueryable Page(this IQueryable source, int page, int pageSize)
	{
		Check.NotNull(source, "source");
		Check.Condition(page, (int p) => p > 0, "page");
		Check.Condition(pageSize, (int ps) => ps > 0, "pageSize");
		return source.Skip((page - 1) * pageSize).Take(pageSize);
	}

	public static IQueryable<TSource> Page<TSource>(this IQueryable<TSource> source, int page, int pageSize)
	{
		Check.NotNull(source, "source");
		Check.Condition(page, (int p) => p > 0, "page");
		Check.Condition(pageSize, (int ps) => ps > 0, "pageSize");
		return Queryable.Take(Queryable.Skip(source, (page - 1) * pageSize), pageSize);
	}

	public static PagedResult PageResult(this IQueryable source, int page, int pageSize, int? rowCount = null)
	{
		Check.NotNull(source, "source");
		Check.Condition(page, (int p) => p > 0, "page");
		Check.Condition(pageSize, (int ps) => ps > 0, "pageSize");
		Check.Condition(rowCount, (int? rc) => !rc.HasValue || rc >= 0, "rowCount");
		PagedResult pagedResult = new PagedResult
		{
			CurrentPage = page,
			PageSize = pageSize,
			RowCount = (rowCount ?? source.Count())
		};
		pagedResult.PageCount = (int)Math.Ceiling((double)pagedResult.RowCount / (double)pageSize);
		pagedResult.Queryable = source.Page(page, pageSize);
		return pagedResult;
	}

	public static PagedResult<TSource> PageResult<TSource>(this IQueryable<TSource> source, int page, int pageSize, int? rowCount = null)
	{
		Check.NotNull(source, "source");
		Check.Condition(page, (int p) => p > 0, "page");
		Check.Condition(pageSize, (int ps) => ps > 0, "pageSize");
		Check.Condition(rowCount, (int? rc) => !rc.HasValue || rc >= 0, "rowCount");
		PagedResult<TSource> pagedResult = new PagedResult<TSource>
		{
			CurrentPage = page,
			PageSize = pageSize,
			RowCount = (rowCount ?? Queryable.Count(source))
		};
		pagedResult.PageCount = (int)Math.Ceiling((double)pagedResult.RowCount / (double)pageSize);
		pagedResult.Queryable = source.Page(page, pageSize);
		return pagedResult;
	}

	public static IQueryable Reverse(this IQueryable source)
	{
		Check.NotNull(source, "source");
		return Queryable.Reverse((IQueryable<object>)source);
	}

	public static IQueryable Select(this IQueryable source, ParsingConfig config, string selector, params object?[] args)
	{
		Check.NotNull(source, "source");
		Check.NotNull(config, "config");
		Check.NotEmpty(selector, "selector");
		Check.Args(args, "args");
		bool createParameterCtor = config.EvaluateGroupByAtDatabase || SupportsLinqToObjects(config, source);
		LambdaExpression lambdaExpression = DynamicExpressionParser.ParseLambda(config, createParameterCtor, source.ElementType, null, selector, args);
		Expression expression = OptimizeExpression(Expression.Call(typeof(Queryable), "Select", new Type[2]
		{
			source.ElementType,
			lambdaExpression.Body.Type
		}, source.Expression, Expression.Quote(lambdaExpression)));
		return source.Provider.CreateQuery(expression);
	}

	public static IQueryable Select(this IQueryable source, string selector, params object?[] args)
	{
		return source.Select(ParsingConfig.Default, selector, args);
	}

	public static IQueryable<TResult> Select<TResult>(this IQueryable source, ParsingConfig config, string selector, params object?[] args)
	{
		Check.NotNull(source, "source");
		Check.NotNull(config, "config");
		Check.NotEmpty(selector, "selector");
		Check.Args(args, "args");
		bool createParameterCtor = config.EvaluateGroupByAtDatabase || SupportsLinqToObjects(config, source);
		LambdaExpression expression = DynamicExpressionParser.ParseLambda(config, createParameterCtor, source.ElementType, typeof(TResult), selector, args);
		Expression expression2 = OptimizeExpression(Expression.Call(typeof(Queryable), "Select", new Type[2]
		{
			source.ElementType,
			typeof(TResult)
		}, source.Expression, Expression.Quote(expression)));
		return source.Provider.CreateQuery<TResult>(expression2);
	}

	public static IQueryable<TResult> Select<TResult>(this IQueryable source, string selector, params object?[] args)
	{
		return source.Select<TResult>(ParsingConfig.Default, selector, args);
	}

	public static IQueryable Select(this IQueryable source, ParsingConfig config, Type resultType, string selector, params object?[] args)
	{
		Check.NotNull(source, "source");
		Check.NotNull(config, "config");
		Check.NotNull(resultType, "resultType");
		Check.NotEmpty(selector, "selector");
		Check.Args(args, "args");
		bool createParameterCtor = config.EvaluateGroupByAtDatabase || SupportsLinqToObjects(config, source);
		LambdaExpression expression = DynamicExpressionParser.ParseLambda(config, createParameterCtor, source.ElementType, resultType, selector, args);
		Expression expression2 = OptimizeExpression(Expression.Call(typeof(Queryable), "Select", new Type[2] { source.ElementType, resultType }, source.Expression, Expression.Quote(expression)));
		return source.Provider.CreateQuery(expression2);
	}

	public static IQueryable Select(this IQueryable source, Type resultType, string selector, params object?[] args)
	{
		return source.Select(ParsingConfig.Default, resultType, selector, args);
	}

	public static IQueryable SelectMany(this IQueryable source, ParsingConfig config, string selector, params object?[] args)
	{
		return SelectManyInternal(source, config, null, selector, args);
	}

	public static IQueryable SelectMany(this IQueryable source, string selector, params object?[] args)
	{
		return source.SelectMany(ParsingConfig.Default, selector, args);
	}

	public static IQueryable SelectMany(this IQueryable source, ParsingConfig config, Type resultType, string selector, params object?[] args)
	{
		Check.NotNull(source, "source");
		Check.NotNull(config, "config");
		Check.NotNull(resultType, "resultType");
		Check.NotEmpty(selector, "selector");
		Check.Args(args, "args");
		return SelectManyInternal(source, config, resultType, selector, args);
	}

	public static IQueryable SelectMany(this IQueryable source, Type resultType, string selector, params object?[] args)
	{
		return source.SelectMany(ParsingConfig.Default, resultType, selector, args);
	}

	private static IQueryable SelectManyInternal(IQueryable source, ParsingConfig config, Type? resultType, string selector, params object?[] args)
	{
		bool createParameterCtor = config.EvaluateGroupByAtDatabase || SupportsLinqToObjects(config, source);
		LambdaExpression lambdaExpression = DynamicExpressionParser.ParseLambda(config, createParameterCtor, source.ElementType, null, selector, args);
		if (resultType == null)
		{
			if (lambdaExpression.Body.Type.IsArray)
			{
				resultType = lambdaExpression.Body.Type.GetElementType();
			}
			else
			{
				Type[] genericArguments = lambdaExpression.Body.Type.GetGenericArguments();
				resultType = (genericArguments.Any() ? genericArguments[0] : typeof(object));
			}
		}
		Type type = typeof(IEnumerable<>).MakeGenericType(resultType);
		Type type2 = source.Expression.Type.GetTypeInfo().GetGenericTypeArguments()[0];
		lambdaExpression = Expression.Lambda(typeof(Func<, >).MakeGenericType(type2, type), lambdaExpression.Body, lambdaExpression.Parameters);
		Expression expression = OptimizeExpression(Expression.Call(typeof(Queryable), "SelectMany", new Type[2] { source.ElementType, resultType }, source.Expression, Expression.Quote(lambdaExpression)));
		return source.Provider.CreateQuery(expression);
	}

	public static IQueryable<TResult> SelectMany<TResult>(this IQueryable source, ParsingConfig config, string selector, params object?[] args)
	{
		Check.NotNull(source, "source");
		Check.NotNull(config, "config");
		Check.NotEmpty(selector, "selector");
		Check.Args(args, "args");
		bool createParameterCtor = config.EvaluateGroupByAtDatabase || SupportsLinqToObjects(config, source);
		LambdaExpression lambdaExpression = DynamicExpressionParser.ParseLambda(config, createParameterCtor, source.ElementType, null, selector, args);
		Type type = source.Expression.Type.GetTypeInfo().GetGenericTypeArguments()[0];
		Type type2 = typeof(IEnumerable<>).MakeGenericType(typeof(TResult));
		lambdaExpression = Expression.Lambda(typeof(Func<, >).MakeGenericType(type, type2), lambdaExpression.Body, lambdaExpression.Parameters);
		Expression expression = OptimizeExpression(Expression.Call(typeof(Queryable), "SelectMany", new Type[2]
		{
			source.ElementType,
			typeof(TResult)
		}, source.Expression, Expression.Quote(lambdaExpression)));
		return source.Provider.CreateQuery<TResult>(expression);
	}

	public static IQueryable<TResult> SelectMany<TResult>(this IQueryable source, string selector, params object?[] args)
	{
		return source.SelectMany<TResult>(ParsingConfig.Default, selector, args);
	}

	public static IQueryable SelectMany(this IQueryable source, ParsingConfig config, string collectionSelector, string resultSelector, object?[]? collectionSelectorArgs = null, params object?[]? resultSelectorArgs)
	{
		return source.SelectMany(collectionSelector, resultSelector, "x", "y", collectionSelectorArgs, resultSelectorArgs);
	}

	public static IQueryable SelectMany(this IQueryable source, string collectionSelector, string resultSelector, object[]? collectionSelectorArgs = null, params object[]? resultSelectorArgs)
	{
		return source.SelectMany(ParsingConfig.Default, collectionSelector, resultSelector, "x", "y", collectionSelectorArgs, resultSelectorArgs);
	}

	public static IQueryable SelectMany(this IQueryable source, ParsingConfig config, string collectionSelector, string resultSelector, string collectionParameterName, string resultParameterName, object?[]? collectionSelectorArgs = null, params object[]? resultSelectorArgs)
	{
		Check.NotNull(source, "source");
		Check.NotNull(config, "config");
		Check.NotEmpty(collectionSelector, "collectionSelector");
		Check.NotEmpty(collectionParameterName, "collectionParameterName");
		Check.NotEmpty(resultSelector, "resultSelector");
		Check.NotEmpty(resultParameterName, "resultParameterName");
		Check.Args(collectionSelectorArgs, "collectionSelectorArgs");
		Check.Args(resultSelectorArgs, "resultSelectorArgs");
		bool createParameterCtor = config.EvaluateGroupByAtDatabase || SupportsLinqToObjects(config, source);
		LambdaExpression lambdaExpression = DynamicExpressionParser.ParseLambda(config, createParameterCtor, source.ElementType, null, collectionSelector, collectionSelectorArgs);
		Type type = source.Expression.Type.GetGenericArguments()[0];
		Type type2 = lambdaExpression.Body.Type.GetGenericArguments()[0];
		Type type3 = typeof(IEnumerable<>).MakeGenericType(type2);
		lambdaExpression = Expression.Lambda(typeof(Func<, >).MakeGenericType(type, type3), lambdaExpression.Body, lambdaExpression.Parameters);
		ParameterExpression parameterExpression = ParameterExpressionHelper.CreateParameterExpression(source.ElementType, collectionParameterName, config.RenameEmptyParameterExpressionNames);
		ParameterExpression parameterExpression2 = ParameterExpressionHelper.CreateParameterExpression(type2, resultParameterName, config.RenameEmptyParameterExpressionNames);
		LambdaExpression lambdaExpression2 = DynamicExpressionParser.ParseLambda(config, createParameterCtor, new ParameterExpression[2] { parameterExpression, parameterExpression2 }, null, resultSelector, resultSelectorArgs);
		Type type4 = lambdaExpression2.Body.Type;
		Expression expression = OptimizeExpression(Expression.Call(typeof(Queryable), "SelectMany", new Type[3] { source.ElementType, type2, type4 }, source.Expression, Expression.Quote(lambdaExpression), Expression.Quote(lambdaExpression2)));
		return source.Provider.CreateQuery(expression);
	}

	public static IQueryable SelectMany(this IQueryable source, string collectionSelector, string resultSelector, string collectionParameterName, string resultParameterName, object?[]? collectionSelectorArgs = null, params object?[]? resultSelectorArgs)
	{
		return source.SelectMany(ParsingConfig.Default, collectionSelector, resultSelector, collectionParameterName, resultParameterName, collectionSelectorArgs, resultSelectorArgs);
	}

	public static dynamic Single(this IQueryable source)
	{
		Check.NotNull(source, "source");
		Expression expression = OptimizeExpression(Expression.Call(typeof(Queryable), "Single", new Type[1] { source.ElementType }, source.Expression));
		return source.Provider.Execute(expression);
	}

	public static dynamic Single(this IQueryable source, ParsingConfig config, string predicate, params object?[] args)
	{
		Check.NotNull(source, "source");
		Check.NotNull(config, "config");
		Check.NotEmpty(predicate, "predicate");
		bool createParameterCtor = SupportsLinqToObjects(config, source);
		LambdaExpression expression = DynamicExpressionParser.ParseLambda(config, createParameterCtor, source.ElementType, null, predicate, args);
		return Execute(_singlePredicate, source, expression);
	}

	public static dynamic Single(this IQueryable source, string predicate, params object?[] args)
	{
		return source.Single(ParsingConfig.Default, predicate, args);
	}

	public static dynamic Single(this IQueryable source, LambdaExpression lambda)
	{
		Check.NotNull(source, "source");
		return Execute(_singlePredicate, source, lambda);
	}

	public static dynamic SingleOrDefault(this IQueryable source)
	{
		Check.NotNull(source, "source");
		Expression expression = OptimizeExpression(Expression.Call(typeof(Queryable), "SingleOrDefault", new Type[1] { source.ElementType }, source.Expression));
		return source.Provider.Execute(expression);
	}

	public static dynamic SingleOrDefault(this IQueryable source, ParsingConfig config, string predicate, params object?[] args)
	{
		Check.NotNull(source, "source");
		Check.NotNull(config, "config");
		Check.NotEmpty(predicate, "predicate");
		Check.Args(args, "args");
		bool createParameterCtor = SupportsLinqToObjects(config, source);
		LambdaExpression expression = DynamicExpressionParser.ParseLambda(config, createParameterCtor, source.ElementType, null, predicate, args);
		return Execute(_singleDefaultPredicate, source, expression);
	}

	public static dynamic SingleOrDefault(this IQueryable source, string predicate, params object?[] args)
	{
		return source.SingleOrDefault(ParsingConfig.Default, predicate, args);
	}

	public static dynamic SingleOrDefault(this IQueryable source, LambdaExpression lambda)
	{
		Check.NotNull(source, "source");
		Check.NotNull(lambda, "lambda");
		return Execute(_singleDefaultPredicate, source, lambda);
	}

	public static IQueryable Skip(this IQueryable source, int count)
	{
		Check.NotNull(source, "source");
		Check.Condition(count, (int x) => x >= 0, "count");
		if (count == 0)
		{
			return source;
		}
		return CreateQuery(_skip, source, Expression.Constant(count));
	}

	public static IQueryable SkipWhile(this IQueryable source, ParsingConfig config, string predicate, params object?[] args)
	{
		Check.NotNull(source, "source");
		Check.NotNull(config, "config");
		Check.NotNull(predicate, "predicate");
		Check.Args(args, "args");
		bool createParameterCtor = SupportsLinqToObjects(config, source);
		LambdaExpression expression = DynamicExpressionParser.ParseLambda(config, createParameterCtor, source.ElementType, null, predicate, args);
		return CreateQuery(_skipWhilePredicate, source, expression);
	}

	public static IQueryable SkipWhile(this IQueryable source, string predicate, params object?[] args)
	{
		return source.SkipWhile(ParsingConfig.Default, predicate, args);
	}

	public static object Sum(this IQueryable source)
	{
		Check.NotNull(source, "source");
		return Execute<object>(QueryableMethodFinder.GetMethod("Sum", source.ElementType), source);
	}

	public static object Sum(this IQueryable source, ParsingConfig config, string predicate, params object?[] args)
	{
		Check.NotNull(source, "source");
		Check.NotNull(config, "config");
		Check.NotEmpty(predicate, "predicate");
		Check.Args(args, "args");
		bool createParameterCtor = SupportsLinqToObjects(config, source);
		LambdaExpression lambdaExpression = DynamicExpressionParser.ParseLambda(config, createParameterCtor, source.ElementType, null, predicate, args);
		return Execute<object>(QueryableMethodFinder.GetMethod("Sum", lambdaExpression.GetReturnType(), 1), source, lambdaExpression);
	}

	public static object Sum(this IQueryable source, string predicate, params object?[] args)
	{
		return source.Sum(ParsingConfig.Default, predicate, args);
	}

	public static object Sum(this IQueryable source, LambdaExpression lambda)
	{
		Check.NotNull(source, "source");
		Check.NotNull(lambda, "lambda");
		return Execute<object>(QueryableMethodFinder.GetMethod("Sum", lambda.GetReturnType(), 1), source, lambda);
	}

	public static IQueryable Take(this IQueryable source, int count)
	{
		Check.NotNull(source, "source");
		Check.Condition(count, (int x) => x >= 0, "count");
		return CreateQuery(_take, source, Expression.Constant(count));
	}

	public static IQueryable TakeWhile(this IQueryable source, ParsingConfig config, string predicate, params object?[] args)
	{
		Check.NotNull(source, "source");
		Check.NotNull(config, "config");
		Check.NotNull(predicate, "predicate");
		Check.Args(args, "args");
		bool createParameterCtor = SupportsLinqToObjects(config, source);
		LambdaExpression expression = DynamicExpressionParser.ParseLambda(config, createParameterCtor, source.ElementType, null, predicate, args);
		return CreateQuery(_takeWhilePredicate, source, expression);
	}

	public static IQueryable TakeWhile(this IQueryable source, string predicate, params object?[] args)
	{
		return source.TakeWhile(ParsingConfig.Default, predicate, args);
	}

	public static IOrderedQueryable<TSource> ThenBy<TSource>(this IOrderedQueryable<TSource> source, ParsingConfig config, string ordering, params object?[] args)
	{
		return (IOrderedQueryable<TSource>)((IOrderedQueryable)source).ThenBy(config, ordering, args);
	}

	public static IOrderedQueryable<TSource> ThenBy<TSource>(this IOrderedQueryable<TSource> source, string ordering, params object?[] args)
	{
		return source.ThenBy(ParsingConfig.Default, ordering, args);
	}

	public static IOrderedQueryable<TSource> ThenBy<TSource>(this IOrderedQueryable<TSource> source, ParsingConfig config, string ordering, IComparer comparer, params object?[] args)
	{
		return (IOrderedQueryable<TSource>)InternalThenBy(source, config, ordering, comparer, args);
	}

	public static IOrderedQueryable<TSource> ThenBy<TSource>(this IOrderedQueryable<TSource> source, string ordering, IComparer comparer, params object?[] args)
	{
		return source.ThenBy(ParsingConfig.Default, ordering, comparer, args);
	}

	public static IOrderedQueryable ThenBy(this IOrderedQueryable source, ParsingConfig config, string ordering, params object?[] args)
	{
		return InternalThenBy(source, config, ordering, null, args);
	}

	public static IOrderedQueryable ThenBy(this IOrderedQueryable source, ParsingConfig config, string ordering, IComparer comparer, params object?[] args)
	{
		return InternalThenBy(source, config, ordering, comparer, args);
	}

	internal static IOrderedQueryable InternalThenBy(IOrderedQueryable source, ParsingConfig config, string ordering, IComparer? comparer, params object?[] args)
	{
		Check.NotNull(source, "source");
		Check.NotNull(config, "config");
		Check.NotEmpty(ordering, "ordering");
		Check.Args(args, "args");
		ParameterExpression[] parameters = new ParameterExpression[1] { ParameterExpressionHelper.CreateParameterExpression(source.ElementType, string.Empty, config.RenameEmptyParameterExpressionNames) };
		IList<DynamicOrdering> list = new ExpressionParser(parameters, ordering, args, config).ParseOrdering(forceThenBy: true);
		Expression expression = source.Expression;
		foreach (DynamicOrdering item in list)
		{
			if (comparer == null)
			{
				expression = Expression.Call(typeof(Queryable), item.MethodName, new Type[2]
				{
					source.ElementType,
					item.Selector.Type
				}, expression, Expression.Quote(Expression.Lambda(item.Selector, parameters)));
			}
			else
			{
				Type type = typeof(IComparer<>).MakeGenericType(item.Selector.Type);
				expression = Expression.Call(typeof(Queryable), item.MethodName, new Type[2]
				{
					source.ElementType,
					item.Selector.Type
				}, expression, Expression.Quote(Expression.Lambda(item.Selector, parameters)), Expression.Constant(comparer, type));
			}
		}
		Expression expression2 = OptimizeExpression(expression);
		return (IOrderedQueryable)source.Provider.CreateQuery(expression2);
	}

	public static IOrderedQueryable ThenBy(this IOrderedQueryable source, string ordering, params object?[] args)
	{
		return source.ThenBy(ParsingConfig.Default, ordering, args);
	}

	public static IOrderedQueryable ThenBy(this IOrderedQueryable source, string ordering, IComparer comparer, params object?[] args)
	{
		return source.ThenBy(ParsingConfig.Default, ordering, comparer, args);
	}

	public static IQueryable<TSource> Where<TSource>(this IQueryable<TSource> source, ParsingConfig config, string predicate, params object?[] args)
	{
		return (IQueryable<TSource>)((IQueryable)source).Where(config, predicate, args);
	}

	public static IQueryable<TSource> Where<TSource>(this IQueryable<TSource> source, string predicate, params object?[] args)
	{
		return source.Where(ParsingConfig.Default, predicate, args);
	}

	public static IQueryable Where(this IQueryable source, ParsingConfig config, string predicate, params object?[] args)
	{
		Check.NotNull(source, "source");
		Check.NotNull(config, "config");
		Check.NotEmpty(predicate, "predicate");
		Check.Args(args, "args");
		bool createParameterCtor = SupportsLinqToObjects(config, source);
		LambdaExpression expression = DynamicExpressionParser.ParseLambda(config, createParameterCtor, source.ElementType, null, predicate, args);
		Expression expression2 = OptimizeExpression(Expression.Call(typeof(Queryable), "Where", new Type[1] { source.ElementType }, source.Expression, Expression.Quote(expression)));
		return source.Provider.CreateQuery(expression2);
	}

	public static IQueryable Where(this IQueryable source, string predicate, params object?[] args)
	{
		return source.Where(ParsingConfig.Default, predicate, args);
	}

	public static IQueryable Where(this IQueryable source, LambdaExpression lambda)
	{
		Check.NotNull(source, "source");
		Check.NotNull(lambda, "lambda");
		Expression expression = OptimizeExpression(Expression.Call(typeof(Queryable), "Where", new Type[1] { source.ElementType }, source.Expression, Expression.Quote(lambda)));
		return source.Provider.CreateQuery(expression);
	}

	public static IQueryable<TSource> Where<TSource>(this IQueryable<TSource> source, LambdaExpression lambda)
	{
		return (IQueryable<TSource>)((IQueryable)source).Where(lambda);
	}

	private static bool SupportsLinqToObjects(ParsingConfig config, IQueryable query)
	{
		return config.QueryableAnalyzer.SupportsLinqToObjects(query);
	}

	private static void CheckOuterAndInnerTypes(ParsingConfig config, bool createParameterCtor, Type outerType, Type innerType, string outerKeySelector, string innerKeySelector, ref LambdaExpression outerSelectorLambda, ref LambdaExpression innerSelectorLambda, params object?[] args)
	{
		IList<Type> selfAndBaseTypes = TypeHelper.GetSelfAndBaseTypes(outerSelectorLambda.Body.Type, excludeObject: true);
		IList<Type> selfAndBaseTypes2 = TypeHelper.GetSelfAndBaseTypes(innerSelectorLambda.Body.Type, excludeObject: true);
		foreach (Type item in selfAndBaseTypes)
		{
			Type type = item;
			foreach (Type item2 in selfAndBaseTypes2)
			{
				Type type2 = item2;
				if (type != type2)
				{
					if (TypeHelper.IsNullableType(item) && !TypeHelper.IsNullableType(item2))
					{
						type2 = ExpressionParser.ToNullableType(item2);
						innerSelectorLambda = DynamicExpressionParser.ParseLambda(config, createParameterCtor, innerType, type2, innerKeySelector, args);
					}
					else if (!TypeHelper.IsNullableType(item) && TypeHelper.IsNullableType(item2))
					{
						type = ExpressionParser.ToNullableType(item);
						outerSelectorLambda = DynamicExpressionParser.ParseLambda(config, createParameterCtor, outerType, type, outerKeySelector, args);
					}
				}
				if (type == type2)
				{
					return;
				}
			}
		}
		throw new ParseException(string.Format(CultureInfo.CurrentCulture, "Types '{0}' and '{1}' are incompatible", outerSelectorLambda.Body.Type, innerSelectorLambda.Body.Type), -1);
	}

	private static IQueryable CreateQuery(MethodInfo operatorMethodInfo, IQueryable source)
	{
		if (operatorMethodInfo.IsGenericMethod)
		{
			operatorMethodInfo = operatorMethodInfo.MakeGenericMethod(source.ElementType);
		}
		Expression expression = OptimizeExpression(Expression.Call(null, operatorMethodInfo, source.Expression));
		return source.Provider.CreateQuery(expression);
	}

	private static IQueryable CreateQuery(MethodInfo operatorMethodInfo, IQueryable source, LambdaExpression expression)
	{
		return CreateQuery(operatorMethodInfo, source, Expression.Quote(expression));
	}

	private static IQueryable CreateQuery(MethodInfo operatorMethodInfo, IQueryable source, Expression expression)
	{
		operatorMethodInfo = ((operatorMethodInfo.GetGenericArguments().Length == 2) ? operatorMethodInfo.MakeGenericMethod(source.ElementType, typeof(object)) : operatorMethodInfo.MakeGenericMethod(source.ElementType));
		return source.Provider.CreateQuery(Expression.Call(null, operatorMethodInfo, source.Expression, expression));
	}

	private static object Execute(MethodInfo operatorMethodInfo, IQueryable source)
	{
		if (operatorMethodInfo.IsGenericMethod)
		{
			operatorMethodInfo = operatorMethodInfo.MakeGenericMethod(source.ElementType);
		}
		Expression expression = OptimizeExpression(Expression.Call(null, operatorMethodInfo, source.Expression));
		return source.Provider.Execute(expression);
	}

	private static TResult Execute<TResult>(MethodInfo operatorMethodInfo, IQueryable source)
	{
		if (operatorMethodInfo.IsGenericMethod)
		{
			operatorMethodInfo = operatorMethodInfo.MakeGenericMethod(source.ElementType);
		}
		Expression expression = OptimizeExpression(Expression.Call(null, operatorMethodInfo, source.Expression));
		return ConvertResultIfNeeded<TResult>(source.Provider.Execute(expression));
	}

	private static object Execute(MethodInfo operatorMethodInfo, IQueryable source, LambdaExpression expression)
	{
		return Execute(operatorMethodInfo, source, Expression.Quote(expression));
	}

	private static object Execute(MethodInfo operatorMethodInfo, IQueryable source, Expression expression)
	{
		operatorMethodInfo = ((operatorMethodInfo.GetGenericArguments().Length == 2) ? operatorMethodInfo.MakeGenericMethod(source.ElementType, typeof(object)) : operatorMethodInfo.MakeGenericMethod(source.ElementType));
		Expression expression2 = OptimizeExpression(Expression.Call(null, operatorMethodInfo, source.Expression, expression));
		return source.Provider.Execute(expression2);
	}

	private static TResult Execute<TResult>(MethodInfo operatorMethodInfo, IQueryable source, LambdaExpression expression)
	{
		return Execute<TResult>(operatorMethodInfo, source, Expression.Quote(expression));
	}

	private static TResult Execute<TResult>(MethodInfo operatorMethodInfo, IQueryable source, Expression expression)
	{
		operatorMethodInfo = ((operatorMethodInfo.GetGenericArguments().Length == 2) ? operatorMethodInfo.MakeGenericMethod(source.ElementType, typeof(TResult)) : operatorMethodInfo.MakeGenericMethod(source.ElementType));
		Expression expression2 = OptimizeExpression(Expression.Call(null, operatorMethodInfo, source.Expression, expression));
		return ConvertResultIfNeeded<TResult>(source.Provider.Execute(expression2));
	}

	private static TResult ConvertResultIfNeeded<TResult>(object result)
	{
		if (result.GetType() == typeof(TResult))
		{
			return (TResult)result;
		}
		return (TResult)Convert.ChangeType(result, typeof(TResult));
	}
}
