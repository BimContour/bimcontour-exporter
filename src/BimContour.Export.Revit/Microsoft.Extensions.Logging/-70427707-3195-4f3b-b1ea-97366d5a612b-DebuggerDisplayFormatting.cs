using System;

namespace Microsoft.Extensions.Logging;

internal static class _003C70427707_002D3195_002D4f3b_002Db1ea_002D97366d5a612b_003EDebuggerDisplayFormatting
{
	internal static string DebuggerToString(string name, ILogger logger)
	{
		LogLevel? logLevel = CalculateEnabledLogLevel(logger);
		string text = "Name = \"" + name + "\"";
		if (logLevel.HasValue)
		{
			return text + $", MinLevel = {logLevel}";
		}
		return text + ", Enabled = false";
	}

	internal static LogLevel? CalculateEnabledLogLevel(ILogger logger)
	{
		ReadOnlySpan<LogLevel> readOnlySpan = new ReadOnlySpan<LogLevel>((LogLevel[])(object)new int[6] { 5, 4, 3, 2, 1, 0 });
		LogLevel? result = null;
		ReadOnlySpan<LogLevel> readOnlySpan2 = readOnlySpan;
		for (int i = 0; i < readOnlySpan2.Length; i++)
		{
			LogLevel logLevel = readOnlySpan2[i];
			if (!logger.IsEnabled(logLevel))
			{
				break;
			}
			result = logLevel;
		}
		return result;
	}
}
