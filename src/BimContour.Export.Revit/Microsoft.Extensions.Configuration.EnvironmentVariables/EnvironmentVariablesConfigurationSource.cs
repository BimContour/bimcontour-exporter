namespace Microsoft.Extensions.Configuration.EnvironmentVariables;

internal class EnvironmentVariablesConfigurationSource : IConfigurationSource
{
	public string? Prefix { get; set; }

	public IConfigurationProvider Build(IConfigurationBuilder builder)
	{
		return new EnvironmentVariablesConfigurationProvider(Prefix);
	}
}
