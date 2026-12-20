using System;
using System.Collections.Generic;

namespace Microsoft.Extensions.Configuration.CommandLine;

internal class CommandLineConfigurationProvider : ConfigurationProvider
{
	private readonly Dictionary<string, string> _switchMappings;

	protected IEnumerable<string> Args { get; }

	public CommandLineConfigurationProvider(IEnumerable<string> args, IDictionary<string, string>? switchMappings = null)
	{
		_003Ce4cd5fa3_002D43dd_002D44ac_002Daef9_002D958863ad3236_003EExceptionPolyfills.ThrowIfNull(args, "args");
		Args = args;
		if (switchMappings != null)
		{
			_switchMappings = GetValidatedSwitchMappingsCopy(switchMappings);
		}
	}

	public override void Load()
	{
		Dictionary<string, string> dictionary = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
		using (IEnumerator<string> enumerator = Args.GetEnumerator())
		{
			while (enumerator.MoveNext())
			{
				string text = enumerator.Current;
				int num = 0;
				if (text.StartsWith("--"))
				{
					num = 2;
				}
				else if (text.StartsWith("-"))
				{
					num = 1;
				}
				else if (text.StartsWith("/"))
				{
					text = "--" + text.Substring(1);
					num = 2;
				}
				int num2 = text.IndexOf('=');
				string key;
				string value2;
				if (num2 < 0)
				{
					if (num == 0)
					{
						continue;
					}
					if (_switchMappings != null && _switchMappings.TryGetValue(text, out string value))
					{
						key = value;
					}
					else
					{
						if (num == 1)
						{
							continue;
						}
						key = text.Substring(num);
					}
					if (!enumerator.MoveNext())
					{
						continue;
					}
					value2 = enumerator.Current;
				}
				else
				{
					string key2 = text.Substring(0, num2);
					if (_switchMappings != null && _switchMappings.TryGetValue(key2, out string value3))
					{
						key = value3;
					}
					else
					{
						if (num == 1)
						{
							throw new FormatException(_003Ce4cd5fa3_002D43dd_002D44ac_002Daef9_002D958863ad3236_003ESR.Format(_003Ce4cd5fa3_002D43dd_002D44ac_002Daef9_002D958863ad3236_003ESR.Error_ShortSwitchNotDefined, text));
						}
						key = text.Substring(num, num2 - num);
					}
					value2 = text.Substring(num2 + 1);
				}
				dictionary[key] = value2;
			}
		}
		Data = dictionary;
	}

	private static Dictionary<string, string> GetValidatedSwitchMappingsCopy(IDictionary<string, string> switchMappings)
	{
		Dictionary<string, string> dictionary = new Dictionary<string, string>(switchMappings.Count, StringComparer.OrdinalIgnoreCase);
		foreach (KeyValuePair<string, string> switchMapping in switchMappings)
		{
			if (!switchMapping.Key.StartsWith("-") && !switchMapping.Key.StartsWith("--"))
			{
				throw new ArgumentException(_003Ce4cd5fa3_002D43dd_002D44ac_002Daef9_002D958863ad3236_003ESR.Format(_003Ce4cd5fa3_002D43dd_002D44ac_002Daef9_002D958863ad3236_003ESR.Error_InvalidSwitchMapping, switchMapping.Key), "switchMappings");
			}
			if (dictionary.ContainsKey(switchMapping.Key))
			{
				throw new ArgumentException(_003Ce4cd5fa3_002D43dd_002D44ac_002Daef9_002D958863ad3236_003ESR.Format(_003Ce4cd5fa3_002D43dd_002D44ac_002Daef9_002D958863ad3236_003ESR.Error_DuplicatedKeyInSwitchMappings, switchMapping.Key), "switchMappings");
			}
			dictionary.Add(switchMapping.Key, switchMapping.Value);
		}
		return dictionary;
	}
}
