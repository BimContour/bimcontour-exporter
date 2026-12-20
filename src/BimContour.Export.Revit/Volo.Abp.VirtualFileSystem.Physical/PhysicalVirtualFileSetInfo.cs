using Microsoft.Extensions.FileProviders;

namespace Volo.Abp.VirtualFileSystem.Physical;

internal class PhysicalVirtualFileSetInfo : VirtualFileSetInfo
{
	public string Root { get; }

	public PhysicalVirtualFileSetInfo(IFileProvider fileProvider, string root)
		: base(fileProvider)
	{
		Root = Check.NotNullOrWhiteSpace(root, "root");
	}
}
