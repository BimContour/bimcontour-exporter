using System.Collections.Generic;
using System.Linq;
using Microsoft.Extensions.FileProviders;
using Microsoft.Extensions.Options;
using Microsoft.Extensions.Primitives;
using Volo.Abp.DependencyInjection;

namespace Volo.Abp.VirtualFileSystem;

internal class VirtualFileProvider : IVirtualFileProvider, IFileProvider, ISingletonDependency
{
	private readonly IFileProvider _hybridFileProvider;

	private readonly AbpVirtualFileSystemOptions _options;

	public VirtualFileProvider(IOptions<AbpVirtualFileSystemOptions> options, IDynamicFileProvider dynamicFileProvider)
	{
		_options = options.Value;
		_hybridFileProvider = CreateHybridProvider(dynamicFileProvider);
	}

	public virtual IFileInfo GetFileInfo(string subpath)
	{
		return _hybridFileProvider.GetFileInfo(subpath);
	}

	public virtual IDirectoryContents GetDirectoryContents(string subpath)
	{
		if (subpath == "")
		{
			subpath = "/";
		}
		return _hybridFileProvider.GetDirectoryContents(subpath);
	}

	public virtual IChangeToken Watch(string filter)
	{
		return _hybridFileProvider.Watch(filter);
	}

	protected virtual IFileProvider CreateHybridProvider(IDynamicFileProvider dynamicFileProvider)
	{
		List<IFileProvider> list = new List<IFileProvider>();
		list.Add(dynamicFileProvider);
		foreach (VirtualFileSetInfo item in _options.FileSets.AsEnumerable().Reverse())
		{
			list.Add(item.FileProvider);
		}
		return new CompositeFileProvider(list);
	}
}
