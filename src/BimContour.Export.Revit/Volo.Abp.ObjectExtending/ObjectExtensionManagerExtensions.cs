using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Threading.Tasks;
using Microsoft.Extensions.DependencyInjection;
using Volo.Abp.Data;

namespace Volo.Abp.ObjectExtending;

internal static class ObjectExtensionManagerExtensions
{
	private static readonly ImmutableList<ObjectExtensionPropertyInfo> EmptyPropertyList = new List<ObjectExtensionPropertyInfo>().ToImmutableList();

	public static ObjectExtensionManager AddOrUpdateProperty<TProperty>(this ObjectExtensionManager objectExtensionManager, Type[] objectTypes, string propertyName, Action<ObjectExtensionPropertyInfo>? configureAction = null)
	{
		return objectExtensionManager.AddOrUpdateProperty(objectTypes, typeof(TProperty), propertyName, configureAction);
	}

	public static ObjectExtensionManager AddOrUpdateProperty<TObject, TProperty>(this ObjectExtensionManager objectExtensionManager, string propertyName, Action<ObjectExtensionPropertyInfo>? configureAction = null) where TObject : IHasExtraProperties
	{
		return objectExtensionManager.AddOrUpdateProperty(typeof(TObject), typeof(TProperty), propertyName, configureAction);
	}

	public static ObjectExtensionManager AddOrUpdateProperty(this ObjectExtensionManager objectExtensionManager, Type[] objectTypes, Type propertyType, string propertyName, Action<ObjectExtensionPropertyInfo>? configureAction = null)
	{
		Check.NotNull(objectTypes, "objectTypes");
		foreach (Type objectType in objectTypes)
		{
			objectExtensionManager.AddOrUpdateProperty(objectType, propertyType, propertyName, configureAction);
		}
		return objectExtensionManager;
	}

	public static ObjectExtensionManager AddOrUpdateProperty(this ObjectExtensionManager objectExtensionManager, Type objectType, Type propertyType, string propertyName, Action<ObjectExtensionPropertyInfo>? configureAction = null)
	{
		Check.NotNull(objectExtensionManager, "objectExtensionManager");
		return objectExtensionManager.AddOrUpdate(objectType, (ObjectExtensionInfo options) =>
		{
			options.AddOrUpdateProperty(propertyType, propertyName, configureAction);
		});
	}

	public static ObjectExtensionPropertyInfo? GetPropertyOrNull<TObject>(this ObjectExtensionManager objectExtensionManager, string propertyName)
	{
		return objectExtensionManager.GetPropertyOrNull(typeof(TObject), propertyName);
	}

	public static ObjectExtensionPropertyInfo? GetPropertyOrNull(this ObjectExtensionManager objectExtensionManager, Type objectType, string propertyName)
	{
		Check.NotNull(objectExtensionManager, "objectExtensionManager");
		Check.NotNull(objectType, "objectType");
		Check.NotNull<string>(propertyName, "propertyName");
		return objectExtensionManager.GetOrNull(objectType)?.GetPropertyOrNull(propertyName);
	}

	public static ImmutableList<ObjectExtensionPropertyInfo> GetProperties<TObject>(this ObjectExtensionManager objectExtensionManager)
	{
		return objectExtensionManager.GetProperties(typeof(TObject));
	}

	public static ImmutableList<ObjectExtensionPropertyInfo> GetProperties(this ObjectExtensionManager objectExtensionManager, Type objectType)
	{
		Check.NotNull(objectExtensionManager, "objectExtensionManager");
		Check.NotNull(objectType, "objectType");
		ObjectExtensionInfo orNull = objectExtensionManager.GetOrNull(objectType);
		if (orNull == null)
		{
			return EmptyPropertyList;
		}
		return orNull.GetProperties();
	}

	public static Task<ImmutableList<ObjectExtensionPropertyInfo>> GetPropertiesAndCheckPolicyAsync<TObject>(this ObjectExtensionManager objectExtensionManager, IServiceProvider serviceProvider)
	{
		return objectExtensionManager.GetPropertiesAndCheckPolicyAsync(typeof(TObject), serviceProvider);
	}

	public static async Task<ImmutableList<ObjectExtensionPropertyInfo>> GetPropertiesAndCheckPolicyAsync(this ObjectExtensionManager objectExtensionManager, Type objectType, IServiceProvider serviceProvider)
	{
		Check.NotNull(objectExtensionManager, "objectExtensionManager");
		Check.NotNull(objectType, "objectType");
		Check.NotNull(serviceProvider, "serviceProvider");
		ExtensionPropertyPolicyChecker extensionPropertyPolicyConfigurationChecker = serviceProvider.GetRequiredService<ExtensionPropertyPolicyChecker>();
		List<ObjectExtensionPropertyInfo> properties = new List<ObjectExtensionPropertyInfo>();
		foreach (ObjectExtensionPropertyInfo propertyInfo in objectExtensionManager.GetProperties(objectType))
		{
			if (await extensionPropertyPolicyConfigurationChecker.CheckPolicyAsync(propertyInfo.Policy).ConfigureAwait(continueOnCapturedContext: false))
			{
				properties.Add(propertyInfo);
			}
		}
		return properties.ToImmutableList();
	}
}
