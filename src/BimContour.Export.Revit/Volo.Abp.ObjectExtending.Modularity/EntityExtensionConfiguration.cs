using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Linq;

namespace Volo.Abp.ObjectExtending.Modularity;

internal class EntityExtensionConfiguration
{
	protected ExtensionPropertyConfigurationDictionary Properties { get; }

	public List<Action<ObjectExtensionValidationContext>> Validators { get; }

	public Dictionary<string, object> Configuration { get; }

	public EntityExtensionConfiguration()
	{
		Properties = new ExtensionPropertyConfigurationDictionary();
		Validators = new List<Action<ObjectExtensionValidationContext>>();
		Configuration = new Dictionary<string, object>();
	}

	public virtual EntityExtensionConfiguration AddOrUpdateProperty<TProperty>(string propertyName, Action<ExtensionPropertyConfiguration>? configureAction = null)
	{
		return AddOrUpdateProperty(typeof(TProperty), propertyName, configureAction);
	}

	public virtual EntityExtensionConfiguration AddOrUpdateProperty(Type propertyType, string propertyName, Action<ExtensionPropertyConfiguration>? configureAction = null)
	{
		Check.NotNull(propertyType, "propertyType");
		Check.NotNull<string>(propertyName, "propertyName");
		ExtensionPropertyConfiguration orAdd = Properties.GetOrAdd(propertyName, () => new ExtensionPropertyConfiguration(this, propertyType, propertyName));
		configureAction?.Invoke(orAdd);
		NormalizeProperty(orAdd);
		if (!orAdd.UI.Lookup.Url.IsNullOrEmpty())
		{
			AddLookupTextProperty(orAdd);
			orAdd.UI.OnTable.IsVisible = false;
		}
		return this;
	}

	private void AddLookupTextProperty(ExtensionPropertyConfiguration propertyInfo)
	{
		string lookupTextPropertyName = propertyInfo.Name + "_Text";
		Properties.GetOrAdd(lookupTextPropertyName, () => new ExtensionPropertyConfiguration(this, typeof(string), lookupTextPropertyName)).DisplayName = propertyInfo.DisplayName;
	}

	public virtual ImmutableList<ExtensionPropertyConfiguration> GetProperties()
	{
		return Properties.Values.OrderBy((ExtensionPropertyConfiguration t) => t.UI.Order).ToImmutableList();
	}

	private static void NormalizeProperty(ExtensionPropertyConfiguration propertyInfo)
	{
		if (!propertyInfo.Api.OnGet.IsAvailable)
		{
			propertyInfo.UI.OnTable.IsVisible = false;
		}
		if (!propertyInfo.Api.OnCreate.IsAvailable)
		{
			propertyInfo.UI.OnCreateForm.IsVisible = false;
		}
		if (!propertyInfo.Api.OnUpdate.IsAvailable)
		{
			propertyInfo.UI.OnEditForm.IsVisible = false;
		}
	}
}
