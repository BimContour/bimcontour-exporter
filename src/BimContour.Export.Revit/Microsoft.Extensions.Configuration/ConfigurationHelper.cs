using System;
using System.IO;

namespace Microsoft.Extensions.Configuration;

internal static class ConfigurationHelper
{
	public static IConfigurationRoot BuildConfiguration(AbpConfigurationBuilderOptions? options = null, Action<IConfigurationBuilder>? builderAction = null)
	{
		if (options == null)
		{
			options = new AbpConfigurationBuilderOptions();
		}
		if (options.BasePath.IsNullOrEmpty())
		{
			options.BasePath = Directory.GetCurrentDirectory();
		}
		IConfigurationBuilder configurationBuilder = new ConfigurationBuilder().SetBasePath(options.BasePath).AddJsonFile(options.FileName + ".json", options.Optional, options.ReloadOnChange).AddJsonFile(options.FileName + ".secrets.json", optional: true, options.ReloadOnChange);
		if (!options.EnvironmentName.IsNullOrEmpty())
		{
			configurationBuilder = configurationBuilder.AddJsonFile(options.FileName + "." + options.EnvironmentName + ".json", optional: true, options.ReloadOnChange);
		}
		if (options.EnvironmentName == "Development")
		{
			if (options.UserSecretsId != null)
			{
				configurationBuilder.AddUserSecrets(options.UserSecretsId);
			}
			else if (options.UserSecretsAssembly != null)
			{
				configurationBuilder.AddUserSecrets(options.UserSecretsAssembly, optional: true);
			}
		}
		configurationBuilder = configurationBuilder.AddEnvironmentVariables(options.EnvironmentVariablesPrefix);
		if (options.CommandLineArgs != null)
		{
			configurationBuilder = configurationBuilder.AddCommandLine(options.CommandLineArgs);
		}
		builderAction?.Invoke(configurationBuilder);
		return configurationBuilder.Build();
	}
}
