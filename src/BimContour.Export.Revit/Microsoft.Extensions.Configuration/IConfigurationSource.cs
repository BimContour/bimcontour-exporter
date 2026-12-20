namespace Microsoft.Extensions.Configuration;

internal interface IConfigurationSource
{
	IConfigurationProvider Build(IConfigurationBuilder builder);
}
