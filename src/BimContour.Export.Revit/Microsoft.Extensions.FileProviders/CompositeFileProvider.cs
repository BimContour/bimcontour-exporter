using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Extensions.FileProviders.Composite;
using Microsoft.Extensions.Primitives;

namespace Microsoft.Extensions.FileProviders;

internal class CompositeFileProvider : IFileProvider
{
	private readonly IFileProvider[] _fileProviders;

	public IEnumerable<IFileProvider> FileProviders => _fileProviders;

	public CompositeFileProvider(params IFileProvider[]? fileProviders)
	{
		_fileProviders = fileProviders ?? Array.Empty<IFileProvider>();
	}

	public CompositeFileProvider(IEnumerable<IFileProvider> fileProviders)
	{
		_003C3ff64367_002D4417_002D44e3_002D897e_002D415bffc5c2c1_003EExceptionPolyfills.ThrowIfNull(fileProviders, "fileProviders");
		_fileProviders = fileProviders.ToArray();
	}

	public IFileInfo GetFileInfo(string subpath)
	{
		IFileProvider[] fileProviders = _fileProviders;
		for (int i = 0; i < fileProviders.Length; i++)
		{
			IFileInfo fileInfo = fileProviders[i].GetFileInfo(subpath);
			if (fileInfo != null && fileInfo.Exists)
			{
				return fileInfo;
			}
		}
		return new NotFoundFileInfo(subpath);
	}

	public IDirectoryContents GetDirectoryContents(string subpath)
	{
		return new CompositeDirectoryContents(_fileProviders, subpath);
	}

	public IChangeToken Watch(string pattern)
	{
		List<IChangeToken> list = new List<IChangeToken>();
		IFileProvider[] fileProviders = _fileProviders;
		for (int i = 0; i < fileProviders.Length; i++)
		{
			IChangeToken changeToken = fileProviders[i].Watch(pattern);
			if ((changeToken != null && !(changeToken is NullChangeToken)) || 1 == 0)
			{
				list.Add(changeToken);
			}
		}
		return list.Count switch
		{
			0 => NullChangeToken.Singleton, 
			1 => list[0], 
			_ => new CompositeChangeToken(list), 
		};
	}
}
