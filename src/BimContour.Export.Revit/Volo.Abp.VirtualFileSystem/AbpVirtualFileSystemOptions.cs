namespace Volo.Abp.VirtualFileSystem;

internal class AbpVirtualFileSystemOptions
{
	public VirtualFileSetList FileSets { get; }

	public AbpVirtualFileSystemOptions()
	{
		FileSets = new VirtualFileSetList();
	}
}
