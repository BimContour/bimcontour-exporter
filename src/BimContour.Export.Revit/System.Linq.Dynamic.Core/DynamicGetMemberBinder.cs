using System.Collections;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Dynamic;
using System.Linq.Expressions;
using System.Reflection;

namespace System.Linq.Dynamic.Core;

internal class DynamicGetMemberBinder : GetMemberBinder
{
	private static readonly MethodInfo DynamicGetMemberMethod = typeof(DynamicGetMemberBinder).GetMethod("GetDynamicMember");

	private readonly ConcurrentDictionary<Tuple<Type, string, bool>, DynamicMetaObject> _metaObjectCache = new ConcurrentDictionary<Tuple<Type, string, bool>, DynamicMetaObject>();

	internal DynamicGetMemberBinder(string name, ParsingConfig? config)
		: base(name, config == null || !config.IsCaseSensitive)
	{
	}

	public override DynamicMetaObject FallbackGetMember(DynamicMetaObject target, DynamicMetaObject? errorSuggestion)
	{
		MethodCallExpression methodCallExpression = Expression.Call(DynamicGetMemberMethod, target.Expression, Expression.Constant(Name), Expression.Constant(IgnoreCase));
		if (target.Value is IDynamicMetaObjectProvider)
		{
			Tuple<Type, string, bool> key = new Tuple<Type, string, bool>(target.LimitType, Name, IgnoreCase);
			return _metaObjectCache.GetOrAdd(key, (Tuple<Type, string, bool> _) =>
			{
				BindingRestrictions typeRestriction = BindingRestrictions.GetTypeRestriction(target.Expression, target.LimitType);
				return new DynamicMetaObject(methodCallExpression, typeRestriction, target.Value);
			});
		}
		return DynamicMetaObject.Create(target.Value, methodCallExpression);
	}

	public static object? GetDynamicMember(object value, string name, bool ignoreCase)
	{
		if (value == null)
		{
			throw new InvalidOperationException();
		}
		if (value is IDictionary<string, object> dictionary)
		{
			return dictionary[name];
		}
		if (value is IDictionary dictionary2)
		{
			return dictionary2[name];
		}
		BindingFlags bindingFlags = BindingFlags.Instance | BindingFlags.Public;
		if (ignoreCase)
		{
			bindingFlags |= BindingFlags.IgnoreCase;
		}
		Type type = value.GetType();
		PropertyInfo property = type.GetProperty(name, bindingFlags);
		if (property == null)
		{
			throw new InvalidOperationException($"Unable to find property '{name}' on type '{type}'.");
		}
		return property.GetValue(value, null);
	}
}
