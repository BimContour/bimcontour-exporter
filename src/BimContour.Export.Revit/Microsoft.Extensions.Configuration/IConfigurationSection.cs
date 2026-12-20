namespace Microsoft.Extensions.Configuration;

internal interface IConfigurationSection : IConfiguration
{
	string Key { get; }

	string Path { get; }

	string? Value { get; set; }
}
