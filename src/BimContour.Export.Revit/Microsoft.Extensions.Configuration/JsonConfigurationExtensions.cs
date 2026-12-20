using System;
using System.IO;
using Microsoft.Extensions.Configuration.Json;
using Microsoft.Extensions.FileProviders;

namespace Microsoft.Extensions.Configuration;

internal static class JsonConfigurationExtensions
{
	public static IConfigurationBuilder AddJsonFile(this IConfigurationBuilder builder, string path)
	{
		return builder.AddJsonFile(null, path, optional: false, reloadOnChange: false);
	}

	public static IConfigurationBuilder AddJsonFile(this IConfigurationBuilder builder, string path, bool optional)
	{
		return builder.AddJsonFile(null, path, optional, reloadOnChange: false);
	}

	public static IConfigurationBuilder AddJsonFile(this IConfigurationBuilder builder, string path, bool optional, bool reloadOnChange)
	{
		return builder.AddJsonFile(null, path, optional, reloadOnChange);
	}

	public static IConfigurationBuilder AddJsonFile(this IConfigurationBuilder builder, IFileProvider? provider, string path, bool optional, bool reloadOnChange)
	{
		_003Cae57adf4_002D7cdf_002D4b1c_002Db563_002D74a0e3f5f15b_003EExceptionPolyfills.ThrowIfNull(builder, "builder");
		if (string.IsNullOrEmpty(path))
		{
			throw new ArgumentException(_003Cae57adf4_002D7cdf_002D4b1c_002Db563_002D74a0e3f5f15b_003ESR.Error_InvalidFilePath, "path");
		}
		return builder.AddJsonFile((JsonConfigurationSource s) =>
		{
			s.FileProvider = provider;
			s.Path = path;
			s.Optional = optional;
			s.ReloadOnChange = reloadOnChange;
			s.ResolveFileProvider();
		});
	}

	public static IConfigurationBuilder AddJsonFile(this IConfigurationBuilder builder, Action<JsonConfigurationSource>? configureSource)
	{
		return builder.Add(configureSource);
	}

	public static IConfigurationBuilder AddJsonStream(this IConfigurationBuilder builder, Stream stream)
	{
		_003Cae57adf4_002D7cdf_002D4b1c_002Db563_002D74a0e3f5f15b_003EExceptionPolyfills.ThrowIfNull(builder, "builder");
		return builder.Add((JsonStreamConfigurationSource s) =>
		{
			s.Stream = stream;
		});
	}
}
