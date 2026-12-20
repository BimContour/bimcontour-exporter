using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Microsoft.Extensions.Configuration;

internal static class ConfigurationRootExtensions
{
	public static string GetDebugView(this IConfigurationRoot root)
	{
		return root.GetDebugView(null);
	}

	public static string GetDebugView(this IConfigurationRoot root, Func<ConfigurationDebugViewContext, string>? processValue)
	{
		StringBuilder stringBuilder = new StringBuilder();
		RecurseChildren(stringBuilder, root.GetChildren(), "");
		return stringBuilder.ToString();
		void RecurseChildren(StringBuilder stringBuilder2, IEnumerable<IConfigurationSection> children, string indent)
		{
			foreach (IConfigurationSection child in children)
			{
				(string, IConfigurationProvider) valueAndProvider = GetValueAndProvider(root, child.Path);
				if (valueAndProvider.Item2 != null)
				{
					string text;
					if (processValue == null)
					{
						(text, _) = valueAndProvider;
					}
					else
					{
						text = processValue(new ConfigurationDebugViewContext(child.Path, child.Key, valueAndProvider.Item1, valueAndProvider.Item2));
					}
					string value = text;
					stringBuilder2.Append(indent).Append(child.Key).Append('=')
						.Append(value)
						.Append(" (")
						.Append(valueAndProvider.Item2)
						.AppendLine(")");
				}
				else
				{
					stringBuilder2.Append(indent).Append(child.Key).AppendLine(":");
				}
				RecurseChildren(stringBuilder2, child.GetChildren(), indent + "  ");
			}
		}
	}

	private static (string Value, IConfigurationProvider Provider) GetValueAndProvider(IConfigurationRoot root, string key)
	{
		foreach (IConfigurationProvider item in root.Providers.Reverse())
		{
			if (item.TryGet(key, out string value))
			{
				return (Value: value, Provider: item);
			}
		}
		return (Value: null, Provider: null);
	}
}
