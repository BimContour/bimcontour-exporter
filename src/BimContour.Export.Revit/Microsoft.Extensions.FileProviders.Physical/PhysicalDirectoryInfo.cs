using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.IO;
using System.Linq;

namespace Microsoft.Extensions.FileProviders.Physical;

internal class PhysicalDirectoryInfo : IFileInfo, IDirectoryContents, IEnumerable<IFileInfo>, IEnumerable
{
	private readonly DirectoryInfo _info;

	private IEnumerable<IFileInfo> _entries;

	private readonly ExclusionFilters _filters;

	public bool Exists => _info.Exists;

	public long Length => -1L;

	public string PhysicalPath => _info.FullName;

	public string Name => _info.Name;

	public DateTimeOffset LastModified => _info.LastWriteTimeUtc;

	public bool IsDirectory => true;

	public PhysicalDirectoryInfo(DirectoryInfo info)
	{
		_info = info;
	}

	internal PhysicalDirectoryInfo(DirectoryInfo info, ExclusionFilters filters)
	{
		_info = info;
		_filters = filters;
	}

	public Stream CreateReadStream()
	{
		throw new InvalidOperationException(_003Cba356830_002Dfbd7_002D4fe9_002D91dc_002D98e06a0c4fc2_003ESR.CannotCreateStream);
	}

	public IEnumerator<IFileInfo> GetEnumerator()
	{
		EnsureInitialized();
		return _entries.GetEnumerator();
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		EnsureInitialized();
		return _entries.GetEnumerator();
	}

	[_003Cba356830_002Dfbd7_002D4fe9_002D91dc_002D98e06a0c4fc2_003EMemberNotNull("_entries")]
	private void EnsureInitialized()
	{
		try
		{
			_entries = (from info in _info.EnumerateFileSystemInfos()
				where !FileSystemInfoHelper.IsExcluded(info, _filters)
				select info).Select((Func<FileSystemInfo, IFileInfo>)((FileSystemInfo info) =>
			{
				if (info is FileInfo info2)
				{
					return new PhysicalFileInfo(info2);
				}
				if (!(info is DirectoryInfo info3))
				{
					throw new InvalidOperationException(_003Cba356830_002Dfbd7_002D4fe9_002D91dc_002D98e06a0c4fc2_003ESR.UnexpectedFileSystemInfo);
				}
				return new PhysicalDirectoryInfo(info3);
			}));
		}
		catch (Exception ex) when ((ex is DirectoryNotFoundException || ex is IOException) ? true : false)
		{
			_entries = Enumerable.Empty<IFileInfo>();
		}
	}
}
