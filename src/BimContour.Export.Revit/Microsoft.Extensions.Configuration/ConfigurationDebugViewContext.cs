namespace Microsoft.Extensions.Configuration;

internal readonly struct ConfigurationDebugViewContext(string path, string key, string? value, IConfigurationProvider configurationProvider)
{
	public string Path { get; } = path;

	public string Key { get; } = key;

	public string? Value { get; } = value;

	public IConfigurationProvider ConfigurationProvider { get; } = configurationProvider;
}
