using System;
using System.IO;
using System.Reflection;
using Microsoft.Extensions.Configuration.UserSecrets;
using Microsoft.Extensions.FileProviders;

namespace Microsoft.Extensions.Configuration;

internal static class UserSecretsConfigurationExtensions
{
	public static IConfigurationBuilder AddUserSecrets<T>(this IConfigurationBuilder configuration) where T : class
	{
		return configuration.AddUserSecrets(typeof(T).Assembly, optional: true, reloadOnChange: false);
	}

	public static IConfigurationBuilder AddUserSecrets<T>(this IConfigurationBuilder configuration, bool optional) where T : class
	{
		return configuration.AddUserSecrets(typeof(T).Assembly, optional, reloadOnChange: false);
	}

	public static IConfigurationBuilder AddUserSecrets<T>(this IConfigurationBuilder configuration, bool optional, bool reloadOnChange) where T : class
	{
		return configuration.AddUserSecrets(typeof(T).Assembly, optional, reloadOnChange);
	}

	public static IConfigurationBuilder AddUserSecrets(this IConfigurationBuilder configuration, Assembly assembly)
	{
		return configuration.AddUserSecrets(assembly, optional: true, reloadOnChange: false);
	}

	public static IConfigurationBuilder AddUserSecrets(this IConfigurationBuilder configuration, Assembly assembly, bool optional)
	{
		return configuration.AddUserSecrets(assembly, optional, reloadOnChange: false);
	}

	public static IConfigurationBuilder AddUserSecrets(this IConfigurationBuilder configuration, Assembly assembly, bool optional, bool reloadOnChange)
	{
		_003C5d5fe6bf_002Dc7c1_002D4a84_002Da071_002Dc3f0d7110960_003EExceptionPolyfills.ThrowIfNull(configuration, "configuration");
		_003C5d5fe6bf_002Dc7c1_002D4a84_002Da071_002Dc3f0d7110960_003EExceptionPolyfills.ThrowIfNull(assembly, "assembly");
		UserSecretsIdAttribute customAttribute = assembly.GetCustomAttribute<UserSecretsIdAttribute>();
		if (customAttribute != null)
		{
			return AddUserSecretsInternal(configuration, customAttribute.UserSecretsId, optional, reloadOnChange);
		}
		if (!optional)
		{
			throw new InvalidOperationException(_003C5d5fe6bf_002Dc7c1_002D4a84_002Da071_002Dc3f0d7110960_003ESR.Format(_003C5d5fe6bf_002Dc7c1_002D4a84_002Da071_002Dc3f0d7110960_003ESR.Error_Missing_UserSecretsIdAttribute, assembly.GetName().Name));
		}
		return configuration;
	}

	public static IConfigurationBuilder AddUserSecrets(this IConfigurationBuilder configuration, string userSecretsId)
	{
		return configuration.AddUserSecrets(userSecretsId, reloadOnChange: false);
	}

	public static IConfigurationBuilder AddUserSecrets(this IConfigurationBuilder configuration, string userSecretsId, bool reloadOnChange)
	{
		return AddUserSecretsInternal(configuration, userSecretsId, optional: true, reloadOnChange);
	}

	private static IConfigurationBuilder AddUserSecretsInternal(IConfigurationBuilder configuration, string userSecretsId, bool optional, bool reloadOnChange)
	{
		_003C5d5fe6bf_002Dc7c1_002D4a84_002Da071_002Dc3f0d7110960_003EExceptionPolyfills.ThrowIfNull(configuration, "configuration");
		_003C5d5fe6bf_002Dc7c1_002D4a84_002Da071_002Dc3f0d7110960_003EExceptionPolyfills.ThrowIfNull(userSecretsId, "userSecretsId");
		return AddSecretsFile(configuration, PathHelper.InternalGetSecretsPathFromSecretsId(userSecretsId, !optional), optional, reloadOnChange);
	}

	private static IConfigurationBuilder AddSecretsFile(IConfigurationBuilder configuration, string secretPath, bool optional, bool reloadOnChange)
	{
		if (string.IsNullOrEmpty(secretPath))
		{
			return configuration;
		}
		string directoryName = Path.GetDirectoryName(secretPath);
		PhysicalFileProvider provider = (Directory.Exists(directoryName) ? new PhysicalFileProvider(directoryName) : null);
		return configuration.AddJsonFile(provider, "secrets.json", optional, reloadOnChange);
	}
}
