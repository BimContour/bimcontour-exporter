using System;
using System.Collections.Generic;

namespace Volo.Abp.ObjectExtending.Modularity;

internal static class ModuleExtensionConfigurationExtensions
{
	public static T ConfigureEntity<T>(this T objectConfiguration, string objectName, Action<EntityExtensionConfiguration> configureAction) where T : ModuleExtensionConfiguration
	{
		EntityExtensionConfiguration orAdd = objectConfiguration.Entities.GetOrAdd(objectName, () => new EntityExtensionConfiguration());
		configureAction(orAdd);
		return objectConfiguration;
	}
}
