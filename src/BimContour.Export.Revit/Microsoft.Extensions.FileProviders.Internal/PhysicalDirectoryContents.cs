using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using Microsoft.Extensions.FileProviders.Physical;

namespace Microsoft.Extensions.FileProviders.Internal;

internal class PhysicalDirectoryContents : IDirectoryContents, IEnumerable<IFileInfo>, IEnumerable
{
	private readonly PhysicalDirectoryInfo _info;

	public bool Exists => _info.Exists;

	public PhysicalDirectoryContents(string directory)
		: this(directory, ExclusionFilters.Sensitive)
	{
	}

	public PhysicalDirectoryContents(string directory, ExclusionFilters filters)
	{
		_003Cba356830_002Dfbd7_002D4fe9_002D91dc_002D98e06a0c4fc2_003EExceptionPolyfills.ThrowIfNull(directory, "directory");
		_info = new PhysicalDirectoryInfo(new DirectoryInfo(directory), filters);
	}

	public IEnumerator<IFileInfo> GetEnumerator()
	{
		return _info.GetEnumerator();
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return _info.GetEnumerator();
	}
}
