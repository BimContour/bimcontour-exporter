using System.IO;
using System.Text;
using System.Threading.Tasks;
using Volo.Abp;
using Volo.Abp.VirtualFileSystem;
using Volo.Abp.VirtualFileSystem.Embedded;

namespace Microsoft.Extensions.FileProviders;

internal static class AbpFileInfoExtensions
{
	public static string ReadAsString(this IFileInfo fileInfo)
	{
		return fileInfo.ReadAsString(Encoding.UTF8);
	}

	public static Task<string> ReadAsStringAsync(this IFileInfo fileInfo)
	{
		return fileInfo.ReadAsStringAsync(Encoding.UTF8);
	}

	public static string ReadAsString(this IFileInfo fileInfo, Encoding encoding)
	{
		Check.NotNull(fileInfo, "fileInfo");
		using Stream stream = fileInfo.CreateReadStream();
		using StreamReader streamReader = new StreamReader(stream, encoding, detectEncodingFromByteOrderMarks: true);
		return streamReader.ReadToEnd();
	}

	public static async Task<string> ReadAsStringAsync(this IFileInfo fileInfo, Encoding encoding)
	{
		Check.NotNull(fileInfo, "fileInfo");
		using Stream stream = fileInfo.CreateReadStream();
		using StreamReader streamReader = new StreamReader(stream, encoding, detectEncodingFromByteOrderMarks: true);
		return await streamReader.ReadToEndAsync().ConfigureAwait(continueOnCapturedContext: false);
	}

	public static byte[] ReadBytes(this IFileInfo fileInfo)
	{
		Check.NotNull(fileInfo, "fileInfo");
		using Stream stream = fileInfo.CreateReadStream();
		return stream.GetAllBytes();
	}

	public static async Task<byte[]> ReadBytesAsync(this IFileInfo fileInfo)
	{
		Check.NotNull(fileInfo, "fileInfo");
		using Stream stream = fileInfo.CreateReadStream();
		return await stream.GetAllBytesAsync().ConfigureAwait(continueOnCapturedContext: false);
	}

	public static string? GetVirtualOrPhysicalPathOrNull(this IFileInfo fileInfo)
	{
		Check.NotNull(fileInfo, "fileInfo");
		if (fileInfo is EmbeddedResourceFileInfo embeddedResourceFileInfo)
		{
			return embeddedResourceFileInfo.VirtualPath;
		}
		if (fileInfo is InMemoryFileInfo inMemoryFileInfo)
		{
			return inMemoryFileInfo.DynamicPath;
		}
		return fileInfo.PhysicalPath;
	}
}
