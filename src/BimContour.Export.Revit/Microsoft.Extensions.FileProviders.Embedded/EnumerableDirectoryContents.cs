using System.Collections;
using System.Collections.Generic;
using Microsoft.AspNetCore.Shared;

namespace Microsoft.Extensions.FileProviders.Embedded;

internal sealed class EnumerableDirectoryContents : IDirectoryContents, IEnumerable<IFileInfo>, IEnumerable
{
	private readonly IEnumerable<IFileInfo> _entries;

	public bool Exists => true;

	public EnumerableDirectoryContents(IEnumerable<IFileInfo> entries)
	{
		_003C1ac23baa_002D269b_002D45c9_002Dafeb_002D23fbb2dd0f50_003EArgumentNullThrowHelper.ThrowIfNull(entries, "entries");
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
