using System;
using System.Collections.Generic;

namespace Volo.Abp.ObjectExtending.Modularity;

internal static class ModuleExtensionConfigurationHelper
{
	private static object SyncLock = new object();

	public static void ApplyEntityConfigurationToEntity(string moduleName, string entityName, Type entityType)
	{
		lock (SyncLock)
		{
			foreach (ExtensionPropertyConfiguration propertyConfiguration in GetPropertyConfigurations(moduleName, entityName))
			{
				if (propertyConfiguration.Entity.IsAvailable && entityType != null)
				{
					ApplyPropertyConfigurationToTypes(propertyConfiguration, new Type[1] { entityType });
				}
			}
		}
	}

	public static void ApplyEntityConfigurationToApi(string moduleName, string objectName, Type[]? getApiTypes = null, Type[]? createApiTypes = null, Type[]? updateApiTypes = null)
	{
		lock (SyncLock)
		{
			foreach (ExtensionPropertyConfiguration propertyConfiguration in GetPropertyConfigurations(moduleName, objectName))
			{
				if (propertyConfiguration.IsAvailableToClients)
				{
					if (propertyConfiguration.Api.OnGet.IsAvailable && getApiTypes != null)
					{
						ApplyPropertyConfigurationToTypes(propertyConfiguration, getApiTypes);
					}
					if (propertyConfiguration.Api.OnCreate.IsAvailable && createApiTypes != null)
					{
						ApplyPropertyConfigurationToTypes(propertyConfiguration, createApiTypes);
					}
					if (propertyConfiguration.Api.OnUpdate.IsAvailable && updateApiTypes != null)
					{
						ApplyPropertyConfigurationToTypes(propertyConfiguration, updateApiTypes);
					}
				}
			}
		}
	}

	public static void ApplyEntityConfigurationToUi(string moduleName, string entityName, Type[]? createFormTypes = null, Type[]? editFormTypes = null)
	{
		lock (SyncLock)
		{
			foreach (ExtensionPropertyConfiguration propertyConfiguration in GetPropertyConfigurations(moduleName, entityName))
			{
				if (propertyConfiguration.IsAvailableToClients)
				{
					if (propertyConfiguration.UI.OnCreateForm.IsVisible && createFormTypes != null)
					{
						ApplyPropertyConfigurationToTypes(propertyConfiguration, createFormTypes);
					}
					if (propertyConfiguration.UI.OnEditForm.IsVisible && editFormTypes != null)
					{
						ApplyPropertyConfigurationToTypes(propertyConfiguration, editFormTypes);
					}
				}
			}
		}
	}

	public static void ApplyEntityConfigurations(string moduleName, string entityName, Type? entityType = null, Type[]? createFormTypes = null, Type[]? editFormTypes = null, Type[]? getApiTypes = null, Type[]? createApiTypes = null, Type[]? updateApiTypes = null)
	{
		lock (SyncLock)
		{
			if (entityType != null)
			{
				ApplyEntityConfigurationToEntity(moduleName, entityName, entityType);
			}
			ApplyEntityConfigurationToApi(moduleName, entityName, getApiTypes, createApiTypes, updateApiTypes);
			ApplyEntityConfigurationToUi(moduleName, entityName, createFormTypes, editFormTypes);
		}
	}

	public static IEnumerable<ExtensionPropertyConfiguration> GetPropertyConfigurations(string moduleName, string entityName)
	{
		lock (SyncLock)
		{
			ModuleExtensionConfiguration orDefault = ObjectExtensionManager.Instance.Modules().GetOrDefault(moduleName);
			if (orDefault == null)
			{
				return Array.Empty<ExtensionPropertyConfiguration>();
			}
			EntityExtensionConfiguration orDefault2 = orDefault.Entities.GetOrDefault(entityName);
			if (orDefault2 == null)
			{
				return Array.Empty<ExtensionPropertyConfiguration>();
			}
			return orDefault2.GetProperties();
		}
	}

	public static void ApplyPropertyConfigurationToTypes(ExtensionPropertyConfiguration propertyConfig, Type[] types)
	{
		lock (SyncLock)
		{
			ObjectExtensionManager.Instance.AddOrUpdateProperty(types, propertyConfig.Type, propertyConfig.Name, (ObjectExtensionPropertyInfo property) =>
			{
				property.Attributes.Clear();
				property.Attributes.AddRange(propertyConfig.Attributes);
				property.DisplayName = propertyConfig.DisplayName;
				property.Validators.AddRange(propertyConfig.Validators);
				property.DefaultValue = propertyConfig.DefaultValue;
				property.DefaultValueFactory = propertyConfig.DefaultValueFactory;
				property.Lookup = propertyConfig.UI.Lookup;
				property.UI.Order = propertyConfig.UI.Order;
				property.UI.CreateModal.IsVisible = propertyConfig.UI.OnCreateForm.IsVisible;
				property.UI.CreateModal.IsReadOnly = propertyConfig.UI.OnCreateForm.IsReadOnly;
				property.UI.EditModal.IsVisible = propertyConfig.UI.OnEditForm.IsVisible;
				property.UI.EditModal.IsReadOnly = propertyConfig.UI.OnEditForm.IsReadOnly;
				property.Policy = propertyConfig.Policy;
				foreach (KeyValuePair<string, object> item in propertyConfig.Configuration)
				{
					property.Configuration[item.Key] = item.Value;
				}
			});
		}
	}
}
