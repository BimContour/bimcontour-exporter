using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;

namespace Microsoft.Extensions.FileProviders.Composite;

internal class CompositeDirectoryContents : IDirectoryContents, IEnumerable<IFileInfo>, IEnumerable
{
	private readonly IList<IFileProvider> _fileProviders;

	private readonly string _subPath;

	private List<IFileInfo> _files;

	private bool _exists;

	private List<IDirectoryContents> _directories;

	public bool Exists
	{
		get
		{
			EnsureDirectoriesAreInitialized();
			return _exists;
		}
	}

	public CompositeDirectoryContents(IList<IFileProvider> fileProviders, string subpath)
	{
		_003C3ff64367_002D4417_002D44e3_002D897e_002D415bffc5c2c1_003EExceptionPolyfills.ThrowIfNull(fileProviders, "fileProviders");
		_fileProviders = fileProviders;
		_subPath = subpath;
	}

	[_003C3ff64367_002D4417_002D44e3_002D897e_002D415bffc5c2c1_003EMemberNotNull("_directories")]
	private void EnsureDirectoriesAreInitialized()
	{
		if (_directories != null)
		{
			return;
		}
		_directories = new List<IDirectoryContents>();
		foreach (IFileProvider fileProvider in _fileProviders)
		{
			IDirectoryContents directoryContents = fileProvider.GetDirectoryContents(_subPath);
			if (directoryContents != null && directoryContents.Exists)
			{
				_exists = true;
				_directories.Add(directoryContents);
			}
		}
	}

	[_003C3ff64367_002D4417_002D44e3_002D897e_002D415bffc5c2c1_003EMemberNotNull("_files")]
	[_003C3ff64367_002D4417_002D44e3_002D897e_002D415bffc5c2c1_003EMemberNotNull("_directories")]
	private void EnsureFilesAreInitialized()
	{
		EnsureDirectoriesAreInitialized();
		if (_files != null)
		{
			return;
		}
		_files = new List<IFileInfo>();
		HashSet<string> hashSet = new HashSet<string>();
		for (int i = 0; i < _directories.Count; i++)
		{
			foreach (IFileInfo item in _directories[i])
			{
				if (hashSet.Add(item.Name))
				{
					_files.Add(item);
				}
			}
		}
	}

	public IEnumerator<IFileInfo> GetEnumerator()
	{
		EnsureFilesAreInitialized();
		return _files.GetEnumerator();
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		EnsureFilesAreInitialized();
		return _files.GetEnumerator();
	}
}
