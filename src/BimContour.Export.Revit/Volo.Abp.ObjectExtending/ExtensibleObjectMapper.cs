using System;
using System.Collections.Generic;
using System.Linq;
using Volo.Abp.Data;

namespace Volo.Abp.ObjectExtending;

internal static class ExtensibleObjectMapper
{
	public static void MapExtraPropertiesTo<TSource, TDestination>(TSource source, TDestination destination, MappingPropertyDefinitionChecks? definitionChecks = null, string[]? ignoredProperties = null) where TSource : IHasExtraProperties where TDestination : IHasExtraProperties
	{
		Check.NotNull(source, "source");
		Check.NotNull(destination, "destination");
		Type typeFromHandle = typeof(TSource);
		Type typeFromHandle2 = typeof(TDestination);
		Check.AssignableTo<IHasExtraProperties>(typeFromHandle, "sourceType");
		Check.AssignableTo<IHasExtraProperties>(typeFromHandle2, "destinationType");
		Check.NotNull(source.ExtraProperties, "ExtraProperties");
		Check.NotNull(destination.ExtraProperties, "ExtraProperties");
		ObjectExtensionInfo orNull = ObjectExtensionManager.Instance.GetOrNull(typeFromHandle);
		ObjectExtensionInfo orNull2 = ObjectExtensionManager.Instance.GetOrNull(typeFromHandle2);
		foreach (KeyValuePair<string, object> extraProperty in source.ExtraProperties)
		{
			if (CanMapProperty(extraProperty.Key, orNull, orNull2, definitionChecks, ignoredProperties))
			{
				destination.SetProperty(extraProperty.Key, extraProperty.Value);
			}
		}
	}

	public static void MapExtraPropertiesTo<TSource, TDestination>(Dictionary<string, object?> sourceDictionary, Dictionary<string, object?> destinationDictionary, MappingPropertyDefinitionChecks? definitionChecks = null, string[]? ignoredProperties = null) where TSource : IHasExtraProperties where TDestination : IHasExtraProperties
	{
		MapExtraPropertiesTo(typeof(TSource), typeof(TDestination), sourceDictionary, destinationDictionary, definitionChecks, ignoredProperties);
	}

	public static void MapExtraPropertiesTo(Type sourceType, Type destinationType, Dictionary<string, object?> sourceDictionary, Dictionary<string, object?> destinationDictionary, MappingPropertyDefinitionChecks? definitionChecks = null, string[]? ignoredProperties = null)
	{
		Check.AssignableTo<IHasExtraProperties>(sourceType, "sourceType");
		Check.AssignableTo<IHasExtraProperties>(destinationType, "destinationType");
		Check.NotNull(sourceDictionary, "sourceDictionary");
		Check.NotNull(destinationDictionary, "destinationDictionary");
		ObjectExtensionInfo orNull = ObjectExtensionManager.Instance.GetOrNull(sourceType);
		ObjectExtensionInfo orNull2 = ObjectExtensionManager.Instance.GetOrNull(destinationType);
		foreach (KeyValuePair<string, object> item in sourceDictionary)
		{
			if (CanMapProperty(item.Key, orNull, orNull2, definitionChecks, ignoredProperties))
			{
				destinationDictionary[item.Key] = item.Value;
			}
		}
	}

	public static bool CanMapProperty<TSource, TDestination>(string propertyName, MappingPropertyDefinitionChecks? definitionChecks = null, string[]? ignoredProperties = null)
	{
		return CanMapProperty(typeof(TSource), typeof(TDestination), propertyName, definitionChecks, ignoredProperties);
	}

	public static bool CanMapProperty(Type sourceType, Type destinationType, string propertyName, MappingPropertyDefinitionChecks? definitionChecks = null, string[]? ignoredProperties = null)
	{
		Check.AssignableTo<IHasExtraProperties>(sourceType, "sourceType");
		Check.AssignableTo<IHasExtraProperties>(destinationType, "destinationType");
		Check.NotNull<string>(propertyName, "propertyName");
		ObjectExtensionInfo orNull = ObjectExtensionManager.Instance.GetOrNull(sourceType);
		ObjectExtensionInfo orNull2 = ObjectExtensionManager.Instance.GetOrNull(destinationType);
		return CanMapProperty(propertyName, orNull, orNull2, definitionChecks, ignoredProperties);
	}

	private static bool CanMapProperty(string propertyName, ObjectExtensionInfo? sourceObjectExtension, ObjectExtensionInfo? destinationObjectExtension, MappingPropertyDefinitionChecks? definitionChecks = null, string[]? ignoredProperties = null)
	{
		Check.NotNull<string>(propertyName, "propertyName");
		if (ignoredProperties != null && Enumerable.Contains(ignoredProperties, propertyName))
		{
			return false;
		}
		if (definitionChecks.HasValue && definitionChecks.Value != MappingPropertyDefinitionChecks.Null)
		{
			if (definitionChecks.Value.HasFlag(MappingPropertyDefinitionChecks.Source))
			{
				if (sourceObjectExtension == null)
				{
					return false;
				}
				if (!sourceObjectExtension.HasProperty(propertyName))
				{
					return false;
				}
			}
			if (definitionChecks.Value.HasFlag(MappingPropertyDefinitionChecks.Destination))
			{
				if (destinationObjectExtension == null)
				{
					return false;
				}
				if (!destinationObjectExtension.HasProperty(propertyName))
				{
					return false;
				}
			}
			return true;
		}
		ObjectExtensionPropertyInfo objectExtensionPropertyInfo = sourceObjectExtension?.GetPropertyOrNull(propertyName);
		ObjectExtensionPropertyInfo objectExtensionPropertyInfo2 = destinationObjectExtension?.GetPropertyOrNull(propertyName);
		if (objectExtensionPropertyInfo != null)
		{
			if (objectExtensionPropertyInfo2 != null)
			{
				return true;
			}
			if (objectExtensionPropertyInfo.CheckPairDefinitionOnMapping == false)
			{
				return true;
			}
		}
		else if (objectExtensionPropertyInfo2 != null && objectExtensionPropertyInfo2.CheckPairDefinitionOnMapping == false)
		{
			return true;
		}
		return false;
	}
}
