using Volo.Abp.ObjectExtending.Modularity;

namespace Volo.Abp.ObjectExtending;

internal static class ModuleObjectExtensionManagerExtensions
{
	private const string ObjectExtensionManagerConfigurationKey = "_Modules";

	public static ModuleExtensionConfigurationDictionary Modules(this ObjectExtensionManager objectExtensionManager)
	{
		Check.NotNull(objectExtensionManager, "objectExtensionManager");
		return objectExtensionManager.Configuration.GetOrAdd("_Modules", (object _) => new ModuleExtensionConfigurationDictionary()) as ModuleExtensionConfigurationDictionary;
	}
}
