using System.Runtime.ExceptionServices;
using Microsoft.Extensions.Logging;
using Volo.Abp.Logging;

namespace System;

internal static class AbpExceptionExtensions
{
	public static void ReThrow(this Exception exception)
	{
		ExceptionDispatchInfo.Capture(exception).Throw();
	}

	public static LogLevel GetLogLevel(this Exception exception, LogLevel defaultLevel = LogLevel.Error)
	{
		return (exception as IHasLogLevel)?.LogLevel ?? defaultLevel;
	}
}
