namespace Microsoft.Extensions.Configuration;

internal static class AbpConfigurationExtensions
{
	public static IConfigurationBuilder AddAppSettingsSecretsJson(this IConfigurationBuilder builder, bool optional = true, bool reloadOnChange = true, string path = "appsettings.secrets.json")
	{
		return builder.AddJsonFile(path, optional, reloadOnChange);
	}
}
