using System;
using Microsoft.Extensions.Logging;

namespace Microsoft.Net.Http.Server;

internal static class LogHelper
{
	internal static void LogInfo(ILogger logger, string data)
	{
		logger?.LogInformation(data);
	}

	internal static void LogDebug(ILogger logger, string location, string data)
	{
		logger?.LogDebug(location + "; " + data);
	}

	internal static void LogDebug(ILogger logger, string location, Exception exception)
	{
		logger?.LogDebug(0, exception, location);
	}

	internal static void LogException(ILogger logger, string location, Exception exception)
	{
		logger?.LogError(0, exception, location);
	}

	internal static void LogError(ILogger logger, string location, string message)
	{
		logger?.LogError(location + "; " + message);
	}
}
