using System;
using System.Diagnostics;
using System.IO;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;
using NLog;
using SevenZip;
using SevenZip.Compression.LZMA;
using Volo.Abp.DependencyInjection;

namespace BimContourCore.Storage.Shared;

internal class LzmaStorageCompressor : IStorageCompressor, ITransientDependency
{
	private readonly ILogger _logger;

	private const int Dictionary = 8388608;

	private static readonly CoderPropID[] PropIDs = new CoderPropID[8]
	{
		CoderPropID.DictionarySize,
		CoderPropID.PosStateBits,
		CoderPropID.LitContextBits,
		CoderPropID.LitPosBits,
		CoderPropID.Algorithm,
		CoderPropID.NumFastBytes,
		CoderPropID.MatchFinder,
		CoderPropID.EndMarker
	};

	private static readonly object[] Properties = new object[8] { 8388608, 2, 3, 0, 2, 128, "bt4", false };

	public LzmaStorageCompressor()
	{
		_logger = LogManager.GetCurrentClassLogger();
	}

	Task IStorageCompressor.CompressAsync(Stream inStream, Stream outStream, CancellationToken cancellationToken)
	{
		if (inStream.CanSeek)
		{
			inStream.Position = 0L;
		}
		string empty = string.Empty;
		string empty2 = string.Empty;
		bool flag = RuntimeInformation.IsOSPlatform(OSPlatform.Windows);
		bool flag2 = RuntimeInformation.IsOSPlatform(OSPlatform.Linux);
		if (flag)
		{
			empty = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "xz.exe");
			empty2 = "xz.exe";
		}
		else if (flag2)
		{
			empty = "/usr/share/doc/xz-utils";
			empty2 = "xz";
		}
		else
		{
			empty = Environment.GetEnvironmentVariable("xz");
			empty2 = "xz";
		}
		bool flag3;
		if (flag)
		{
			flag3 = File.Exists(empty);
		}
		else
		{
			flag3 = (flag2 ? Directory.Exists(empty) : (!string.IsNullOrWhiteSpace(empty)));
		}
		_logger.Trace("Compressor path - " + empty + ", Compressor name - " + empty2 + ", " + $"CompressorExists - {flag3}");
		if (flag3)
		{
			string fileName = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString());
			using TempFile tempFile = new TempFile(fileName);
			long num = 0L;
			using (FileStream fileStream = File.Create(tempFile.FileName))
			{
				inStream.CopyTo(fileStream);
				num = fileStream.Length;
			}
			_logger.Trace("Start xz utility process");
			using Process process = new Process();
			process.StartInfo = new ProcessStartInfo
			{
				FileName = empty2,
				Arguments = "-z -c --format=lzma " + tempFile.FileName,
				RedirectStandardOutput = true,
				UseShellExecute = false,
				CreateNoWindow = true
			};
			process.Exited += (object sender, EventArgs args) =>
			{
				_logger.Trace("xz utility process exited");
			};
			try
			{
				bool flag4 = process.Start();
				using StreamReader streamReader = process.StandardOutput;
				if (streamReader == null)
				{
					throw new Exception("xz.exe CompressedStreamReader is null");
				}
				streamReader.BaseStream.CopyTo(outStream);
				_logger.Trace("CompressAsync using xz.exe tool, " + $"Input compressing stream size - {inStream.Length / 1024} KB, " + $"TempFileStream to compress size - {num / 1024} KB, " + $"Output compressing stream size - {outStream.Length / 1024} KB");
				process.WaitForExit();
			}
			catch (Exception value)
			{
				_logger.Error(value);
				SevenZipCompress(inStream, outStream);
			}
		}
		else
		{
			SevenZipCompress(inStream, outStream);
		}
		return Task.CompletedTask;
	}

	async Task IStorageCompressor.DecompressAsync(Stream inStream, Stream outStream, CancellationToken cancellationToken)
	{
		if (inStream.CanSeek)
		{
			inStream.Position = 0L;
		}
		_ = string.Empty;
		_ = string.Empty;
		bool isWinOs = RuntimeInformation.IsOSPlatform(OSPlatform.Windows);
		bool isLinOs = RuntimeInformation.IsOSPlatform(OSPlatform.Linux);
		string decompressorPath;
		string decompressorName;
		if (isWinOs)
		{
			decompressorPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "xz.exe");
			decompressorName = "xz.exe";
		}
		else if (isLinOs)
		{
			decompressorPath = "/usr/share/doc/xz-utils";
			decompressorName = "xz";
		}
		else
		{
			decompressorPath = Environment.GetEnvironmentVariable("xz");
			decompressorName = "xz";
		}
		bool decompressorExists;
		if (isWinOs)
		{
			decompressorExists = File.Exists(decompressorPath);
		}
		else
		{
			decompressorExists = (isLinOs ? Directory.Exists(decompressorPath) : (!string.IsNullOrWhiteSpace(decompressorPath)));
		}
		_logger.Trace("Decompressor path - " + decompressorPath + ", Decompressor name - " + decompressorName + ", " + $"DecompressorExists - {decompressorExists}");
		if (decompressorExists)
		{
			string tempCompressedFilePath = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString());
			using TempFile tempCompressedFile = new TempFile(tempCompressedFilePath);
			long tempCompressedStreamLength = 0L;
			using (FileStream tempCompressedStream = File.Create(tempCompressedFile.FileName))
			{
				inStream.CopyTo(tempCompressedStream);
				tempCompressedStreamLength = tempCompressedStream.Length;
			}
			_logger.Trace("Start xz utility process");
			using Process process = new Process();
			process.StartInfo = new ProcessStartInfo
			{
				FileName = decompressorName,
				Arguments = "-d -c --format=lzma " + tempCompressedFile.FileName,
				RedirectStandardOutput = true,
				UseShellExecute = false,
				CreateNoWindow = true
			};
			process.Exited += (object sender, EventArgs args) =>
			{
				_logger.Trace("xz utility process exited");
			};
			try
			{
				process.Start();
				using StreamReader decompressedStreamReader = process.StandardOutput;
				if (decompressedStreamReader == null)
				{
					throw new Exception("xz.exe CompressedStreamReader is null");
				}
				decompressedStreamReader.BaseStream.CopyTo(outStream);
				_logger.Trace("DecompressAsync using xz.exe tool, " + $"Input decompressing stream size - {inStream.Length / 1024} KB, " + $"TempFileStream to decompress size - {tempCompressedStreamLength / 1024} KB, " + $"Output decompressed stream size - {outStream.Length / 1024} KB");
				process.WaitForExit();
			}
			catch (Exception value)
			{
				_logger.Error(value);
				await SevenZipDecompressAsync(inStream, outStream, cancellationToken);
			}
		}
		else
		{
			await SevenZipDecompressAsync(inStream, outStream, cancellationToken);
		}
	}

	private async Task SevenZipDecompressAsync(Stream inStream, Stream outStream, CancellationToken cancellationToken)
	{
		if (inStream.CanSeek)
		{
			inStream.Position = 0L;
		}
		Decoder decoder = new Decoder();
		if (inStream.CanSeek)
		{
			inStream.Seek(0L, SeekOrigin.Begin);
		}
		byte[] numArray = new byte[5];
		if (await inStream.ReadAsync(numArray, 0, 5, cancellationToken) != 5)
		{
			throw new Exception("input .lzma is too short");
		}
		long outSize = 0L;
		int index = 0;
		while (index < 8)
		{
			int num = inStream.ReadByte();
			if (num < 0)
			{
				throw new Exception("Can't Read 1");
			}
			outSize |= (long)((ulong)(byte)num << 8 * index);
			int num2 = index + 1;
			index = num2;
		}
		decoder.SetDecoderProperties(numArray);
		long inSize = inStream.Length - inStream.Position;
		decoder.Code(inStream, outStream, inSize, outSize, null);
		_logger.Trace("SevenZipDecompressAsync using c# SevenZip lib, " + $"Input compressing stream size - {inStream.Length / 1024} KB, " + $"Output compressing stream size - {outStream.Length / 1024} KB");
	}

	private void SevenZipCompress(Stream inStream, Stream outStream)
	{
		Encoder encoder = new Encoder();
		encoder.SetCoderProperties(PropIDs, Properties);
		encoder.WriteCoderProperties(outStream);
		long length = inStream.Length;
		for (int i = 0; i < 8; i++)
		{
			outStream.WriteByte((byte)(length >> 8 * i));
		}
		encoder.Code(inStream, outStream, -1L, -1L, null);
		_logger.Trace("SevenZipCompress using c# SevenZip lib, " + $"Input compressing stream size - {inStream.Length / 1024} KB, " + $"Output compressed stream size - {outStream.Length / 1024} KB");
	}
}
