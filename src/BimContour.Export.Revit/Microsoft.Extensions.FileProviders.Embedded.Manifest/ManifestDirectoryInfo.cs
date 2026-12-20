using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using Microsoft.AspNetCore.Shared;

namespace Microsoft.Extensions.FileProviders.Embedded.Manifest;

internal sealed class ManifestDirectoryInfo : IFileInfo, IDirectoryContents, IEnumerable<IFileInfo>, IEnumerable
{
	private IFileInfo[] _entries;

	public Assembly Assembly { get; }

	public bool Exists => true;

	public long Length => -1L;

	public string? PhysicalPath => null;

	public string Name => Directory.Name;

	public DateTimeOffset LastModified { get; }

	public bool IsDirectory => true;

	public ManifestDirectory Directory { get; }

	public ManifestDirectoryInfo(Assembly assembly, ManifestDirectory directory, DateTimeOffset lastModified)
	{
		_003C1ac23baa_002D269b_002D45c9_002Dafeb_002D23fbb2dd0f50_003EArgumentNullThrowHelper.ThrowIfNull(assembly, "assembly");
		_003C1ac23baa_002D269b_002D45c9_002Dafeb_002D23fbb2dd0f50_003EArgumentNullThrowHelper.ThrowIfNull(directory, "directory");
		Assembly = assembly;
		Directory = directory;
		LastModified = lastModified;
	}

	public Stream CreateReadStream()
	{
		throw new InvalidOperationException("Cannot create a stream for a directory.");
	}

	public IEnumerator<IFileInfo> GetEnumerator()
	{
		return EnsureEntries().GetEnumerator();
		IEnumerable<IFileInfo> EnsureEntries()
		{
			return _entries ?? (_entries = ResolveEntries().ToArray());
		}
		IEnumerable<IFileInfo> ResolveEntries()
		{
			if (Directory == ManifestEntry.UnknownPath)
			{
				return Array.Empty<IFileInfo>();
			}
			List<IFileInfo> list = new List<IFileInfo>();
			foreach (ManifestEntry child in Directory.Children)
			{
				IFileInfo fileInfo;
				if (!(child is ManifestFile file))
				{
					if (!(child is ManifestDirectory directory))
					{
						throw new InvalidOperationException("Unknown entry type");
					}
					fileInfo = new ManifestDirectoryInfo(Assembly, directory, LastModified);
				}
				else
				{
					fileInfo = new ManifestFileInfo(Assembly, file, LastModified);
				}
				IFileInfo item = fileInfo;
				list.Add(item);
			}
			return list;
		}
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return GetEnumerator();
	}
}
