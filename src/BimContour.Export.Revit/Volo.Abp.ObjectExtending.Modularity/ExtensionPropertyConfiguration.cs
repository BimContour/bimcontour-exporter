using System;
using System.Collections.Generic;
using Volo.Abp.Localization;
using Volo.Abp.Reflection;

namespace Volo.Abp.ObjectExtending.Modularity;

internal class ExtensionPropertyConfiguration : IHasNameWithLocalizableDisplayName, IBasicObjectExtensionPropertyInfo
{
	public EntityExtensionConfiguration EntityExtensionConfiguration { get; }

	public string Name { get; }

	public Type Type { get; }

	public List<Attribute> Attributes { get; }

	public List<Action<ObjectExtensionPropertyValidationContext>> Validators { get; }

	public ILocalizableString? DisplayName { get; set; }

	public Dictionary<string, object> Configuration { get; }

	public bool IsAvailableToClients { get; set; } = true;

	public ExtensionPropertyEntityConfiguration Entity { get; }

	public ExtensionPropertyUiConfiguration UI { get; }

	public ExtensionPropertyApiConfiguration Api { get; }

	public ExtensionPropertyPolicyConfiguration Policy { get; }

	public object? DefaultValue { get; set; }

	public Func<object>? DefaultValueFactory { get; set; }

	public ExtensionPropertyConfiguration(EntityExtensionConfiguration entityExtensionConfiguration, Type type, string name)
	{
		EntityExtensionConfiguration = Check.NotNull(entityExtensionConfiguration, "entityExtensionConfiguration");
		Type = Check.NotNull(type, "type");
		Name = Check.NotNull<string>(name, "name");
		Configuration = new Dictionary<string, object>();
		Attributes = new List<Attribute>();
		Validators = new List<Action<ObjectExtensionPropertyValidationContext>>();
		Entity = new ExtensionPropertyEntityConfiguration();
		UI = new ExtensionPropertyUiConfiguration();
		Api = new ExtensionPropertyApiConfiguration();
		Policy = new ExtensionPropertyPolicyConfiguration();
		Attributes.AddRange(ExtensionPropertyHelper.GetDefaultAttributes(Type));
		DefaultValue = TypeHelper.GetDefaultValue(Type);
	}

	public object? GetDefaultValue()
	{
		return ExtensionPropertyHelper.GetDefaultValue(Type, DefaultValueFactory, DefaultValue);
	}
}
