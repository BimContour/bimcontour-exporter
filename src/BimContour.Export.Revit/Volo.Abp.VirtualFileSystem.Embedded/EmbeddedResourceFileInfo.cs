using System;
using System.IO;
using System.Reflection;
using Microsoft.Extensions.FileProviders;

namespace Volo.Abp.VirtualFileSystem.Embedded;

internal class EmbeddedResourceFileInfo : IFileInfo
{
	private long? _length;

	private readonly Assembly _assembly;

	private readonly string _resourcePath;

	public bool Exists => true;

	public long Length
	{
		get
		{
			if (!_length.HasValue)
			{
				using Stream stream = _assembly.GetManifestResourceStream(_resourcePath);
				_length = stream.Length;
			}
			return _length.Value;
		}
	}

	public string? PhysicalPath => null;

	public string VirtualPath { get; }

	public string Name { get; }

	public DateTimeOffset LastModified { get; }

	public bool IsDirectory => false;

	public EmbeddedResourceFileInfo(Assembly assembly, string resourcePath, string virtualPath, string name, DateTimeOffset lastModified)
	{
		_assembly = assembly;
		_resourcePath = resourcePath;
		VirtualPath = virtualPath;
		Name = name;
		LastModified = lastModified;
	}

	public Stream CreateReadStream()
	{
		Stream manifestResourceStream = _assembly.GetManifestResourceStream(_resourcePath);
		if (!_length.HasValue && manifestResourceStream != null)
		{
			_length = manifestResourceStream.Length;
		}
		return manifestResourceStream;
	}

	public override string ToString()
	{
		return "[EmbeddedResourceFileInfo] " + Name + " (" + VirtualPath + ")";
	}
}
