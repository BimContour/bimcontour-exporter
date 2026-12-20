using System.Collections.Generic;

namespace Volo.Abp.ObjectExtending.Modularity;

internal class ModuleExtensionConfiguration
{
	public EntityExtensionConfigurationDictionary Entities { get; }

	public Dictionary<string, object> Configuration { get; }

	public ModuleExtensionConfiguration()
	{
		Entities = new EntityExtensionConfigurationDictionary();
		Configuration = new Dictionary<string, object>();
	}
}
