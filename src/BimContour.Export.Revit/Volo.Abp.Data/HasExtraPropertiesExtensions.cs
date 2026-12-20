using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using Volo.Abp.ObjectExtending;
using Volo.Abp.Reflection;

namespace Volo.Abp.Data;

internal static class HasExtraPropertiesExtensions
{
	public static bool HasProperty(this IHasExtraProperties source, string name)
	{
		return source.ExtraProperties.ContainsKey(name);
	}

	public static object? GetProperty(this IHasExtraProperties source, string name, object? defaultValue = null)
	{
		return source.ExtraProperties.GetOrDefault(name) ?? defaultValue;
	}

	public static TProperty? GetProperty<TProperty>(this IHasExtraProperties source, string name, TProperty? defaultValue = default(TProperty?))
	{
		TProperty val = TypeHelper.ChangeTypePrimitiveExtended<TProperty>(source.GetProperty(name, (object?)defaultValue));
		if (val == null)
		{
			return defaultValue;
		}
		return val;
	}

	public static TSource SetProperty<TSource>(this TSource source, string name, object? value, bool validate = true) where TSource : IHasExtraProperties
	{
		if (validate)
		{
			ExtensibleObjectValidator.CheckValue(source, name, value);
		}
		source.ExtraProperties[name] = value;
		return source;
	}

	public static TSource RemoveProperty<TSource>(this TSource source, string name) where TSource : IHasExtraProperties
	{
		source.ExtraProperties.Remove(name);
		return source;
	}

	public static TSource SetDefaultsForExtraProperties<TSource>(this TSource source, Type? objectType = null) where TSource : IHasExtraProperties
	{
		if (objectType == null)
		{
			objectType = typeof(TSource);
		}
		foreach (ObjectExtensionPropertyInfo property in ObjectExtensionManager.Instance.GetProperties(objectType))
		{
			if (!source.HasProperty(property.Name))
			{
				source.ExtraProperties[property.Name] = property.GetDefaultValue();
			}
		}
		return source;
	}

	public static void SetDefaultsForExtraProperties(object source, Type objectType)
	{
		if (!(source is IHasExtraProperties))
		{
			throw new ArgumentException("Given source object does not implement the IHasExtraProperties interface!", "source");
		}
		((IHasExtraProperties)source).SetDefaultsForExtraProperties(objectType);
	}

	public static void SetExtraPropertiesToRegularProperties(this IHasExtraProperties source)
	{
		foreach (PropertyInfo item in (from x in source.GetType().GetProperties()
			where source.ExtraProperties.ContainsKey(x.Name) && x.GetSetMethod(nonPublic: true) != null
			select x).ToList())
		{
			item.SetValue(source, source.ExtraProperties[item.Name]);
			source.RemoveProperty(item.Name);
		}
	}

	public static bool HasSameExtraProperties(this IHasExtraProperties source, IHasExtraProperties other)
	{
		Check.NotNull(source, "source");
		Check.NotNull(other, "other");
		return source.ExtraProperties.HasSameItems(other.ExtraProperties);
	}
}
