using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;

namespace Microsoft.Extensions.Configuration;

internal sealed class ConfigurationSectionDebugView
{
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private readonly IConfigurationSection _section;

	public string Path { get; }

	public string Key => _section.Key;

	public string FullPath => _section.Path;

	public string? Value => _section.Value;

	public IConfigurationProvider? Provider { get; }

	public ConfigurationSectionDebugView(IConfigurationSection section, string path, IConfigurationProvider? provider)
	{
		_section = section;
		Path = path;
		Provider = provider;
	}

	public override string ToString()
	{
		string text = "Path = " + Path;
		if (Value != null)
		{
			text = text + ", Value = " + Value;
		}
		if (Provider != null)
		{
			text += $", Provider = {Provider}";
		}
		return text;
	}

	internal static List<ConfigurationSectionDebugView> FromConfiguration(IConfiguration current, IConfigurationRoot root)
	{
		List<ConfigurationSectionDebugView> list = new List<ConfigurationSectionDebugView>();
		Stack<IConfiguration> stack = new Stack<IConfiguration>();
		stack.Push(current);
		int startIndex = ((current is IConfigurationSection configurationSection) ? (configurationSection.Path.Length + 1) : 0);
		while (stack.Count > 0)
		{
			IConfiguration configuration = stack.Pop();
			if (configuration is IConfigurationSection configurationSection2 && configuration != current)
			{
				IConfigurationProvider valueProvider = GetValueProvider(root, configurationSection2.Path);
				string path = configurationSection2.Path.Substring(startIndex);
				list.Add(new ConfigurationSectionDebugView(configurationSection2, path, valueProvider));
			}
			foreach (IConfigurationSection child in configuration.GetChildren())
			{
				stack.Push(child);
			}
		}
		list.Sort((ConfigurationSectionDebugView i1, ConfigurationSectionDebugView i2) => ConfigurationKeyComparer.Instance.Compare(i1.Path, i2.Path));
		return list;
	}

	internal static IConfigurationProvider? GetValueProvider(IConfigurationRoot root, string key)
	{
		foreach (IConfigurationProvider item in root.Providers.Reverse())
		{
			if (item.TryGet(key, out string _))
			{
				return item;
			}
		}
		return null;
	}
}
