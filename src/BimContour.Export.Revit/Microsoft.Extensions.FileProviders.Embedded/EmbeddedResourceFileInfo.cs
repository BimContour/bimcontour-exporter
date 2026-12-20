using System;
using System.IO;
using System.Reflection;

namespace Microsoft.Extensions.FileProviders.Embedded;

internal class EmbeddedResourceFileInfo : IFileInfo
{
	private readonly Assembly _assembly;

	private readonly string _resourcePath;

	private long? _length;

	public bool Exists => true;

	public long Length
	{
		get
		{
			if (!_length.HasValue)
			{
				using Stream stream = GetManifestResourceStream();
				_length = stream.Length;
			}
			return _length.Value;
		}
	}

	public string? PhysicalPath => null;

	public string Name { get; }

	public DateTimeOffset LastModified { get; }

	public bool IsDirectory => false;

	public EmbeddedResourceFileInfo(Assembly assembly, string resourcePath, string name, DateTimeOffset lastModified)
	{
		_assembly = assembly;
		_resourcePath = resourcePath;
		Name = name;
		LastModified = lastModified;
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
		return _assembly.GetManifestResourceStream(_resourcePath) ?? throw new InvalidOperationException("Couldn't get resource at '" + _resourcePath + "'.");
	}
}
