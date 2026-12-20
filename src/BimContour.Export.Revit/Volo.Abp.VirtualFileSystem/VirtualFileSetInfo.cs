using Microsoft.Extensions.FileProviders;

namespace Volo.Abp.VirtualFileSystem;

internal class VirtualFileSetInfo
{
	public IFileProvider FileProvider { get; }

	public VirtualFileSetInfo(IFileProvider fileProvider)
	{
		FileProvider = Check.NotNull(fileProvider, "fileProvider");
	}
}
