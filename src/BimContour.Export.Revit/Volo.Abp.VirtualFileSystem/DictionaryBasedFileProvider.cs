using System;
using System.Collections.Generic;
using Microsoft.Extensions.FileProviders;
using Microsoft.Extensions.Primitives;

namespace Volo.Abp.VirtualFileSystem;

internal abstract class DictionaryBasedFileProvider : IFileProvider
{
	protected abstract IDictionary<string, IFileInfo> Files { get; }

	public virtual IFileInfo GetFileInfo(string? subpath)
	{
		if (subpath == null)
		{
			return new NotFoundFileInfo(subpath);
		}
		IFileInfo orDefault = Files.GetOrDefault(NormalizePath(subpath));
		if (orDefault == null)
		{
			return new NotFoundFileInfo(subpath);
		}
		return orDefault;
	}

	public virtual IDirectoryContents GetDirectoryContents(string subpath)
	{
		if (!GetFileInfo(subpath).IsDirectory)
		{
			return NotFoundDirectoryContents.Singleton;
		}
		List<IFileInfo> list = new List<IFileInfo>();
		string text = subpath.EnsureEndsWith('/');
		foreach (IFileInfo value in Files.Values)
		{
			string virtualOrPhysicalPathOrNull = value.GetVirtualOrPhysicalPathOrNull();
			if (virtualOrPhysicalPathOrNull != null && virtualOrPhysicalPathOrNull.StartsWith(text) && !virtualOrPhysicalPathOrNull.Substring(text.Length).Contains("/"))
			{
				list.Add(value);
			}
		}
		return new EnumerableDirectoryContents(list);
	}

	public virtual IChangeToken Watch(string filter)
	{
		return NullChangeToken.Singleton;
	}

	protected virtual string NormalizePath(string subpath)
	{
		return subpath;
	}
}
