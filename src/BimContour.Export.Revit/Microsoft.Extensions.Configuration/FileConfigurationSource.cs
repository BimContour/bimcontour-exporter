using System;
using System.Diagnostics.CodeAnalysis;
using System.IO;
using Microsoft.Extensions.FileProviders;

namespace Microsoft.Extensions.Configuration;

internal abstract class FileConfigurationSource : IConfigurationSource
{
	public IFileProvider? FileProvider { get; set; }

	public string? Path
	{
		get;
		[param: _003Cb31907d0_002D9be7_002D4d10_002Db6a3_002D6eeb22f33a85_003EDisallowNull]
		set;
	}

	public bool Optional { get; set; }

	public bool ReloadOnChange { get; set; }

	public int ReloadDelay { get; set; } = 250;

	public Action<FileLoadExceptionContext>? OnLoadException { get; set; }

	public abstract IConfigurationProvider Build(IConfigurationBuilder builder);

	public void EnsureDefaults(IConfigurationBuilder builder)
	{
		if (FileProvider == null)
		{
			IFileProvider fileProvider = (FileProvider = builder.GetFileProvider());
		}
		if (OnLoadException == null)
		{
			Action<FileLoadExceptionContext> action = (OnLoadException = builder.GetFileLoadExceptionHandler());
		}
	}

	public void ResolveFileProvider()
	{
		if (FileProvider == null && !string.IsNullOrEmpty(Path) && System.IO.Path.IsPathRooted(Path))
		{
			string directoryName = System.IO.Path.GetDirectoryName(Path);
			string text = System.IO.Path.GetFileName(Path);
			while (!string.IsNullOrEmpty(directoryName) && !Directory.Exists(directoryName))
			{
				text = System.IO.Path.Combine(System.IO.Path.GetFileName(directoryName), text);
				directoryName = System.IO.Path.GetDirectoryName(directoryName);
			}
			if (Directory.Exists(directoryName))
			{
				FileProvider = new PhysicalFileProvider(directoryName);
				Path = text;
			}
		}
	}
}
