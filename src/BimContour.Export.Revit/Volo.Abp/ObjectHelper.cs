using System;
using System.Collections.Concurrent;
using System.Linq;
using System.Linq.Expressions;
using System.Reflection;

namespace Volo.Abp;

internal static class ObjectHelper
{
	private static readonly ConcurrentDictionary<string, PropertyInfo?> _cachedObjectProperties = new ConcurrentDictionary<string, PropertyInfo>();

	public static void TrySetProperty<TObject, TValue>(TObject obj, Expression<Func<TObject, TValue>> propertySelector, Func<TValue> valueFactory, params Type[] ignoreAttributeTypes)
	{
		TrySetProperty(obj, propertySelector, (TObject x) => valueFactory(), ignoreAttributeTypes);
	}

	public static void TrySetProperty<TObject, TValue>(TObject obj, Expression<Func<TObject, TValue>> propertySelector, Func<TObject, TValue> valueFactory, params Type[]? ignoreAttributeTypes)
	{
		string key = string.Format("{0}-{1}-{2}", obj?.GetType().FullName, propertySelector, (ignoreAttributeTypes != null) ? ("-" + string.Join("-", ignoreAttributeTypes.Select((Type x) => x.FullName))) : "");
		_cachedObjectProperties.GetOrAdd(key, PropertyFactory)?.SetValue(obj, valueFactory(obj));
		PropertyInfo? PropertyFactory(string _)
		{
			MemberExpression memberExpression;
			switch (propertySelector.Body.NodeType)
			{
			case ExpressionType.Convert:
				memberExpression = propertySelector.Body.As<UnaryExpression>().Operand as MemberExpression;
				break;
			case ExpressionType.MemberAccess:
				memberExpression = propertySelector.Body.As<MemberExpression>();
				break;
			default:
				return null;
			}
			if (memberExpression == null)
			{
				return null;
			}
			PropertyInfo propertyInfo = obj?.GetType().GetProperties().FirstOrDefault((PropertyInfo x) => x.Name == memberExpression.Member.Name);
			if (propertyInfo == null)
			{
				return null;
			}
			if (propertyInfo.GetSetMethod(nonPublic: true) == null)
			{
				return null;
			}
			if (ignoreAttributeTypes != null && ignoreAttributeTypes.Any((Type ignoreAttribute) => propertyInfo.IsDefined(ignoreAttribute, inherit: true)))
			{
				return null;
			}
			return propertyInfo;
		}
	}
}
