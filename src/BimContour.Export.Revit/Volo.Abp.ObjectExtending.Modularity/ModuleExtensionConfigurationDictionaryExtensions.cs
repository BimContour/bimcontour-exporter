using System;
using System.Collections.Generic;

namespace Volo.Abp.ObjectExtending.Modularity;

internal static class ModuleExtensionConfigurationDictionaryExtensions
{
	public static ModuleExtensionConfigurationDictionary ConfigureModule<T>(this ModuleExtensionConfigurationDictionary configurationDictionary, string moduleName, Action<T> configureAction) where T : ModuleExtensionConfiguration, new()
	{
		Check.NotNull<string>(moduleName, "moduleName");
		Check.NotNull(configureAction, "configureAction");
		configureAction((T)configurationDictionary.GetOrAdd(moduleName, () => new T()));
		return configurationDictionary;
	}
}
