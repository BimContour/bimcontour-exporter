using System;
using Microsoft.Extensions.FileProviders;

namespace Microsoft.Extensions.Configuration;

internal static class FileConfigurationExtensions
{
	private const string FileProviderKey = "FileProvider";

	private const string FileLoadExceptionHandlerKey = "FileLoadExceptionHandler";

	public static IConfigurationBuilder SetFileProvider(this IConfigurationBuilder builder, IFileProvider fileProvider)
	{
		_003Cb31907d0_002D9be7_002D4d10_002Db6a3_002D6eeb22f33a85_003EExceptionPolyfills.ThrowIfNull(builder, "builder");
		_003Cb31907d0_002D9be7_002D4d10_002Db6a3_002D6eeb22f33a85_003EExceptionPolyfills.ThrowIfNull(fileProvider, "fileProvider");
		builder.Properties["FileProvider"] = fileProvider;
		return builder;
	}

	public static IFileProvider GetFileProvider(this IConfigurationBuilder builder)
	{
		_003Cb31907d0_002D9be7_002D4d10_002Db6a3_002D6eeb22f33a85_003EExceptionPolyfills.ThrowIfNull(builder, "builder");
		if (builder.Properties.TryGetValue("FileProvider", out object value))
		{
			return (IFileProvider)value;
		}
		return new PhysicalFileProvider(AppContext.BaseDirectory ?? string.Empty);
	}

	public static IConfigurationBuilder SetBasePath(this IConfigurationBuilder builder, string basePath)
	{
		_003Cb31907d0_002D9be7_002D4d10_002Db6a3_002D6eeb22f33a85_003EExceptionPolyfills.ThrowIfNull(builder, "builder");
		_003Cb31907d0_002D9be7_002D4d10_002Db6a3_002D6eeb22f33a85_003EExceptionPolyfills.ThrowIfNull(basePath, "basePath");
		return builder.SetFileProvider(new PhysicalFileProvider(basePath));
	}

	public static IConfigurationBuilder SetFileLoadExceptionHandler(this IConfigurationBuilder builder, Action<FileLoadExceptionContext> handler)
	{
		_003Cb31907d0_002D9be7_002D4d10_002Db6a3_002D6eeb22f33a85_003EExceptionPolyfills.ThrowIfNull(builder, "builder");
		builder.Properties["FileLoadExceptionHandler"] = handler;
		return builder;
	}

	public static Action<FileLoadExceptionContext>? GetFileLoadExceptionHandler(this IConfigurationBuilder builder)
	{
		_003Cb31907d0_002D9be7_002D4d10_002Db6a3_002D6eeb22f33a85_003EExceptionPolyfills.ThrowIfNull(builder, "builder");
		if (builder.Properties.TryGetValue("FileLoadExceptionHandler", out object value))
		{
			return value as Action<FileLoadExceptionContext>;
		}
		return null;
	}
}
