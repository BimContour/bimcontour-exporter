using System;

namespace Microsoft.Extensions.Configuration;

[AttributeUsage(AttributeTargets.Property)]
internal sealed class ConfigurationKeyNameAttribute : Attribute
{
	public string Name { get; }

	public ConfigurationKeyNameAttribute(string name)
	{
		Name = name;
	}
}
