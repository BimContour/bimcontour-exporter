using System.IO;
using System.Threading;

namespace Volo.Abp.Internal.Telemetry.Helpers;

internal static class MutexExecutor
{
	private const string MutexName = "Global\\MyFileReadMutex";

	private const int TimeoutMilliseconds = 3000;

	public static string? ReadFileSafely(string filePath)
	{
		using Mutex mutex = new Mutex(initiallyOwned: false, "Global\\MyFileReadMutex");
		if (!mutex.WaitOne(3000))
		{
			return null;
		}
		try
		{
			if (!File.Exists(filePath))
			{
				return null;
			}
			return File.ReadAllText(filePath);
		}
		catch (IOException)
		{
			return null;
		}
		finally
		{
			try
			{
				mutex.ReleaseMutex();
			}
			catch
			{
			}
		}
	}
}
