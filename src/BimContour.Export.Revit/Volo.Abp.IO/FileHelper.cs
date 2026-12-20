using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Threading.Tasks;
using Volo.Abp.Text;

namespace Volo.Abp.IO;

internal static class FileHelper
{
	public static bool DeleteIfExists(string filePath)
	{
		if (!File.Exists(filePath))
		{
			return false;
		}
		File.Delete(filePath);
		return true;
	}

	public static string? GetExtension(string fileNameWithExtension)
	{
		Check.NotNull<string>(fileNameWithExtension, "fileNameWithExtension");
		int num = fileNameWithExtension.LastIndexOf('.');
		if (num < 0)
		{
			return null;
		}
		return fileNameWithExtension.Substring(num + 1);
	}

	public static async Task<string> ReadAllTextAsync(string path)
	{
		using StreamReader reader = File.OpenText(path);
		return await reader.ReadToEndAsync().ConfigureAwait(continueOnCapturedContext: false);
	}

	public static async Task<byte[]> ReadAllBytesAsync(string path)
	{
		using FileStream stream = File.Open(path, FileMode.Open, FileAccess.Read, FileShare.Read);
		byte[] result = new byte[stream.Length];
		await stream.ReadAsync(result, 0, (int)stream.Length).ConfigureAwait(continueOnCapturedContext: false);
		return result;
	}

	public static async Task<string[]> ReadAllLinesAsync(string path, Encoding? encoding = null, FileMode fileMode = FileMode.Open, FileAccess fileAccess = FileAccess.Read, FileShare fileShare = FileShare.Read, int bufferSize = 4096, FileOptions fileOptions = FileOptions.Asynchronous | FileOptions.SequentialScan)
	{
		if (encoding == null)
		{
			encoding = Encoding.UTF8;
		}
		List<string> lines = new List<string>();
		using (FileStream stream = new FileStream(path, fileMode, fileAccess, fileShare, bufferSize, fileOptions))
		{
			using StreamReader reader = new StreamReader(stream, encoding);
			string item;
			while ((item = await reader.ReadLineAsync().ConfigureAwait(continueOnCapturedContext: false)) != null)
			{
				lines.Add(item);
			}
		}
		return lines.ToArray();
	}

	public static async Task<string> ReadFileWithoutBomAsync(string path)
	{
		return StringHelper.ConvertFromBytesWithoutBom(await ReadAllBytesAsync(path).ConfigureAwait(continueOnCapturedContext: false));
	}
}
