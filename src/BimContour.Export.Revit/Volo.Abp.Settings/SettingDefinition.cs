using System.Collections.Generic;
using Volo.Abp.Localization;

namespace Volo.Abp.Settings;

internal class SettingDefinition
{
	private ILocalizableString _displayName;

	public string Name { get; }

	public ILocalizableString DisplayName
	{
		get
		{
			return _displayName;
		}
		set
		{
			_displayName = Check.NotNull(value, "value");
		}
	}

	public ILocalizableString? Description { get; set; }

	public string? DefaultValue { get; set; }

	public bool IsVisibleToClients { get; set; }

	public List<string> Providers { get; }

	public bool IsInherited { get; set; }

	public Dictionary<string, object> Properties { get; }

	public bool IsEncrypted { get; set; }

	public SettingDefinition(string name, string? defaultValue = null, ILocalizableString? displayName = null, ILocalizableString? description = null, bool isVisibleToClients = false, bool isInherited = true, bool isEncrypted = false)
	{
		Name = name;
		DefaultValue = defaultValue;
		IsVisibleToClients = isVisibleToClients;
		DisplayName = displayName ?? new FixedLocalizableString(name);
		Description = description;
		IsInherited = isInherited;
		IsEncrypted = isEncrypted;
		Properties = new Dictionary<string, object>();
		Providers = new List<string>();
	}

	public virtual SettingDefinition WithProperty(string key, object value)
	{
		Properties[key] = value;
		return this;
	}

	public virtual SettingDefinition WithProviders(params string[] providers)
	{
		if (!providers.IsNullOrEmpty())
		{
			Providers.AddIfNotContains(providers);
		}
		return this;
	}
}
