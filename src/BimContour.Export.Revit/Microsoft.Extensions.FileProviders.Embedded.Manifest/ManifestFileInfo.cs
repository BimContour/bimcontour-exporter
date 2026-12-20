using System;
using System.IO;
using System.Reflection;
using Microsoft.AspNetCore.Shared;

namespace Microsoft.Extensions.FileProviders.Embedded.Manifest;

internal sealed class ManifestFileInfo : IFileInfo
{
	private long? _length;

	public Assembly Assembly { get; }

	public ManifestFile ManifestFile { get; }

	public bool Exists => true;

	public long Length => EnsureLength();

	public string? PhysicalPath => null;

	public string Name => ManifestFile.Name;

	public DateTimeOffset LastModified { get; }

	public bool IsDirectory => false;

	public ManifestFileInfo(Assembly assembly, ManifestFile file, DateTimeOffset lastModified)
	{
		_003C1ac23baa_002D269b_002D45c9_002Dafeb_002D23fbb2dd0f50_003EArgumentNullThrowHelper.ThrowIfNull(assembly, "assembly");
		_003C1ac23baa_002D269b_002D45c9_002Dafeb_002D23fbb2dd0f50_003EArgumentNullThrowHelper.ThrowIfNull(file, "file");
		Assembly = assembly;
		ManifestFile = file;
		LastModified = lastModified;
	}

	private long EnsureLength()
	{
		if (!_length.HasValue)
		{
			using Stream stream = GetManifestResourceStream();
			_length = stream.Length;
		}
		return _length.Value;
	}

	public Stream CreateReadStream()
	{
		Stream manifestResourceStream = GetManifestResourceStream();
		if (!_length.HasValue)
		{
			_length = manifestResourceStream.Length;
		}
		return manifestResourceStream;
	}

	private Stream GetManifestResourceStream()
	{
		return Assembly.GetManifestResourceStream(ManifestFile.ResourcePath) ?? throw new InvalidOperationException("Couldn't get resource at '" + ManifestFile.ResourcePath + "'.");
	}
}
