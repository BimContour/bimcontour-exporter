namespace Microsoft.Extensions.Configuration.Json;

internal class JsonConfigurationSource : FileConfigurationSource
{
	public override IConfigurationProvider Build(IConfigurationBuilder builder)
	{
		EnsureDefaults(builder);
		return new JsonConfigurationProvider(this);
	}
}
