using System.Collections;
using System.Collections.Generic;
using Microsoft.Extensions.FileProviders;

namespace Volo.Abp.VirtualFileSystem;

internal class EnumerableDirectoryContents : IDirectoryContents, IEnumerable<IFileInfo>, IEnumerable
{
	private readonly IEnumerable<IFileInfo> _entries;

	public bool Exists => true;

	public EnumerableDirectoryContents(IEnumerable<IFileInfo> entries)
	{
		Check.NotNull(entries, "entries");
		_entries = entries;
	}

	public IEnumerator<IFileInfo> GetEnumerator()
	{
		return _entries.GetEnumerator();
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return _entries.GetEnumerator();
	}
}
