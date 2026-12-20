using System;
using System.Diagnostics.CodeAnalysis;
using System.IO;
using System.Reflection;
using Microsoft.AspNetCore.Shared;
using Microsoft.Extensions.FileProviders.Embedded.Manifest;
using Microsoft.Extensions.Primitives;

namespace Microsoft.Extensions.FileProviders;

internal class ManifestEmbeddedFileProvider : IFileProvider
{
	private readonly DateTimeOffset _lastModified;

	public Assembly Assembly { get; }

	internal EmbeddedFilesManifest Manifest { get; }

	public ManifestEmbeddedFileProvider(Assembly assembly)
		: this(assembly, ManifestParser.Parse(assembly), ResolveLastModified(assembly))
	{
	}

	public ManifestEmbeddedFileProvider(Assembly assembly, string root)
		: this(assembly, root, ResolveLastModified(assembly))
	{
	}

	public ManifestEmbeddedFileProvider(Assembly assembly, string root, DateTimeOffset lastModified)
		: this(assembly, ManifestParser.Parse(assembly).Scope(root), lastModified)
	{
	}

	public ManifestEmbeddedFileProvider(Assembly assembly, string root, string manifestName, DateTimeOffset lastModified)
		: this(assembly, ManifestParser.Parse(assembly, manifestName).Scope(root), lastModified)
	{
	}

	internal ManifestEmbeddedFileProvider(Assembly assembly, EmbeddedFilesManifest manifest, DateTimeOffset lastModified)
	{
		_003C1ac23baa_002D269b_002D45c9_002Dafeb_002D23fbb2dd0f50_003EArgumentNullThrowHelper.ThrowIfNull(assembly, "assembly");
		_003C1ac23baa_002D269b_002D45c9_002Dafeb_002D23fbb2dd0f50_003EArgumentNullThrowHelper.ThrowIfNull(manifest, "manifest");
		Assembly = assembly;
		Manifest = manifest;
		_lastModified = lastModified;
	}

	public IDirectoryContents GetDirectoryContents(string subpath)
	{
		ManifestEntry manifestEntry = Manifest.ResolveEntry(subpath);
		if (manifestEntry == null || manifestEntry == ManifestEntry.UnknownPath)
		{
			return NotFoundDirectoryContents.Singleton;
		}
		if (!(manifestEntry is ManifestDirectory directory))
		{
			return NotFoundDirectoryContents.Singleton;
		}
		return new ManifestDirectoryInfo(Assembly, directory, _lastModified);
	}

	public IFileInfo GetFileInfo(string subpath)
	{
		ManifestEntry manifestEntry = Manifest.ResolveEntry(subpath);
		if (manifestEntry != null)
		{
			if (!(manifestEntry is ManifestFile file))
			{
				if (manifestEntry is ManifestDirectory manifestDirectory && manifestDirectory != ManifestEntry.UnknownPath)
				{
					return new NotFoundFileInfo(manifestDirectory.Name);
				}
				return new NotFoundFileInfo(subpath);
			}
			return new ManifestFileInfo(Assembly, file, _lastModified);
		}
		return new NotFoundFileInfo(subpath);
	}

	public IChangeToken Watch(string filter)
	{
		_003C1ac23baa_002D269b_002D45c9_002Dafeb_002D23fbb2dd0f50_003EArgumentNullThrowHelper.ThrowIfNull(filter, "filter");
		return NullChangeToken.Singleton;
	}

	[_003C1ac23baa_002D269b_002D45c9_002Dafeb_002D23fbb2dd0f50_003EUnconditionalSuppressMessage("SingleFile", "IL3000:Assembly.Location", Justification = "The code handles if the Assembly.Location is empty. Workaround https://github.com/dotnet/runtime/issues/83607")]
	private static DateTimeOffset ResolveLastModified(Assembly assembly)
	{
		DateTimeOffset result = DateTimeOffset.UtcNow;
		string location = assembly.Location;
		if (!string.IsNullOrEmpty(location))
		{
			try
			{
				result = File.GetLastWriteTimeUtc(location);
			}
			catch (PathTooLongException)
			{
			}
			catch (UnauthorizedAccessException)
			{
			}
		}
		return result;
	}
}
