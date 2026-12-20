using System;
using System.Diagnostics.CodeAnalysis;
using System.IO;

namespace Microsoft.Extensions.FileProviders;

internal class NotFoundFileInfo : IFileInfo
{
	public bool Exists => false;

	public bool IsDirectory => false;

	public DateTimeOffset LastModified => DateTimeOffset.MinValue;

	public long Length => -1L;

	public string Name { get; }

	public string? PhysicalPath => null;

	public NotFoundFileInfo(string name)
	{
		Name = name;
	}

	[_003Caa0ea16a_002Da1bf_002D4330_002D9fc4_002D98a847ece838_003EDoesNotReturn]
	public Stream CreateReadStream()
	{
		throw new FileNotFoundException(_003Caa0ea16a_002Da1bf_002D4330_002D9fc4_002D98a847ece838_003ESR.Format(_003Caa0ea16a_002Da1bf_002D4330_002D9fc4_002D98a847ece838_003ESR.FileNotExists, Name));
	}
}
