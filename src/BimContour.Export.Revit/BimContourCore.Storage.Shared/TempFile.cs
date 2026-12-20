using System;
using System.IO;

namespace BimContourCore.Storage.Shared;

internal sealed class TempFile : IDisposable
{
	public string FileName { get; }

	public TempFile(IStorageFile file)
		: this(file.Type + "." + file.Name)
	{
	}

	public TempFile(string fileName)
	{
		string text = $"{fileName}.{Guid.NewGuid()}.temp";
		string text2 = Environment.GetEnvironmentVariable("CUSTOM_TEMP_DIR") ?? Path.GetTempPath();
		string text3 = (string.IsNullOrWhiteSpace(text2) ? text.ToString() : Path.Combine(text2, text.ToString()));
		string directoryName = Path.GetDirectoryName(text3);
		if (!string.IsNullOrWhiteSpace(directoryName) && !Directory.Exists(directoryName))
		{
			Directory.CreateDirectory(directoryName);
		}
		FileName = text3;
	}

	public void Dispose()
	{
		if (File.Exists(FileName))
		{
			File.Delete(FileName);
		}
	}
}
